using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Application.Common.Interfaces;
using Domain.Common;
using Domain.Constants;
using Domain.Entities.Sad.Sp;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class RoomUsageTests
{
    private const string Route = "/api/reports/teaching-management/room-usage";
    private const string Filters = "?from=2024-05-08&to=2024-05-31&room=F101&school=2";
    private const string ClientId = "SADInformes";
    private const string Access = "PERMISSION_" + Permission.REPORT_ACCESS;
    private const string View = "PERMISSION_" + Permission.REPORT_VIEW_TEACHING_MANAGEMENT;

    [Fact]
    public async Task Report_and_export_use_the_same_legacy_filters_and_keep_attendance_values()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = CreateHost(tokens, procedures);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken(ClientId, Access, View));

        var catalogue = await client.GetFromJsonAsync<JsonElement>(Route + "/filters");
        var filterData = catalogue.GetProperty("data");
        Assert.Equal("%", filterData.GetProperty("rooms")[0].GetProperty("value").GetString());
        Assert.Equal("F101", filterData.GetProperty("rooms")[1].GetProperty("value").GetString());
        Assert.Equal("POSTGRADO FT", filterData.GetProperty("schools")[2].GetProperty("text").GetString());

        var report = await client.GetFromJsonAsync<JsonElement>(Route + "/report" + Filters);
        var row = Assert.Single(report.GetProperty("data").GetProperty("rows").EnumerateArray());
        Assert.Equal(3, row.GetProperty("scheduledClasses").GetInt32());
        Assert.Equal(2, row.GetProperty("attendance").GetInt32());
        Assert.Equal(66.67m, row.GetProperty("attendancePercentage").GetDecimal());

        using var response = await client.GetAsync(Route + "/export" + Filters);
        response.EnsureSuccessStatusCode();
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            response.Content.Headers.ContentType?.MediaType);
        using var archive = new ZipArchive(await response.Content.ReadAsStreamAsync());
        using var worksheet = new StreamReader(archive.GetEntry("xl/worksheets/sheet1.xml")!.Open());
        Assert.Contains("66.67", await worksheet.ReadToEndAsync());
        Assert.Collection(procedures.Calls,
            call => Assert.Equal(("08-05-2024", "31-05-2024", "F101", "2"), call),
            call => Assert.Equal(("08-05-2024", "31-05-2024", "F101", "2"), call));
    }

    [Fact]
    public async Task Invalid_filters_and_module_access_alone_do_not_query_the_report()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = CreateHost(tokens, procedures);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken(ClientId, Access));

        foreach (var suffix in new[] { "/filters", "/report", "/export" })
        {
            using var denied = await client.GetAsync(Route + suffix + Filters);
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        }

        client.SetBearer(tokens.CreateToken(ClientId, Access, View));
        using var reversed = await client.GetAsync(Route + "/report?from=2024-05-31&to=2024-05-08");
        using var invalidSchool = await client.GetAsync(Route + "/export" + Filters.Replace("school=2", "school=4"));
        Assert.Equal(HttpStatusCode.BadRequest, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalidSchool.StatusCode);
        Assert.Empty(procedures.Calls);
    }

    private static WebApplicationFactory<Program> CreateHost(TokenFactory tokens, Procedures procedures) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, ClientId);
            });
        });

    private sealed class Procedures() : SadContextProcedures(new SadContext(new DbContextOptions<SadContext>()))
    {
        public List<(string? From, string? To, string? Room, string? School)> Calls { get; } = [];

        public override Task<List<SpRecSalasResult>?> SpRec_SalasAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecSalasResult>?>([new() { Cod_Sala = "F101", Sala = "Sala F101" }]);

        public override Task<List<SpRecUsoDeSalasResult>?> SpRec_UsodeSalasAsync(
            string? desde, string? hasta, string? sala, string? escuela,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Calls.Add((desde, hasta, sala, escuela));
            return Task.FromResult<List<SpRecUsoDeSalasResult>?>(
            [
                new()
                {
                    Fecha = new DateTime(2024, 5, 8, 10, 0, 0), Catedra = "MBA101/01 Finanzas",
                    Tipo = "CÁTEDRA", Sala = "F101", ClasesProgramadas = 3, Asistencia = 2,
                    PorcentajeAsistencia = 66.67m, Escuela = "POSTGRADO FT",
                },
            ]);
        }
    }
}
