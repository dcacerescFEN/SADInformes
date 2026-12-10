using System.IO.Compression;
using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using Application.Common.Interfaces;
using Application.Common.Settings;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class PendingRecordsTests
{
    private const string Route = "/api/reports/see/pending-records";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string See = "PERMISSION_REPORT_VIEW_SEE";

    [Fact]
    public async Task Uses_the_legacy_period_catalog_and_exports_both_counts_as_numbers()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, See));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        var data = filters.RootElement.GetProperty("data");
        Assert.Equal("20121", data.GetProperty("defaultPeriod").GetString());
        Assert.Equal(new[] { "20262", "20121" }, data.GetProperty("periods").EnumerateArray().Select(value => value.GetString()));

        using var response = await client.GetAsync(Route + "/report?period=20262");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl!.NoStore);
        using var report = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var row = report.RootElement.GetProperty("data").GetProperty("rows")[0];
        Assert.Equal("DOC100", row.GetProperty("courseCode").GetString());
        Assert.Equal(4, row.GetProperty("pendingCount").GetInt32());
        Assert.Equal(8, row.GetProperty("nonPendingCount").GetInt32());

        using var export = await client.GetAsync(Route + "/export?period=20262");
        export.EnsureSuccessStatusCode();
        Assert.True(export.Headers.CacheControl!.NoStore);
        Assert.Equal("Listado.xlsx", export.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        using var zip = new ZipArchive(await export.Content.ReadAsStreamAsync());
        using var sheet = zip.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        var xml = XDocument.Load(sheet);
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var headers = xml.Descendants(ns + "row").First().Descendants(ns + "t").Select(cell => cell.Value).ToArray();
        Assert.Equal(6, headers.Length);
        Assert.Equal(new[] { "CantidadPendiente", "CantidadNoPendiente" }, headers[4..6]);
        Assert.Equal(new[] { "4", "8" }, xml.Descendants(ns + "v").Select(cell => cell.Value));
        Assert.Equal(new[] { "20262", "20262" }, procedures.Calls);
    }

    [Theory]
    [InlineData("20120")]
    [InlineData("2026A")]
    [InlineData("202621")]
    public async Task Rejects_periods_outside_the_legacy_catalog_before_running_the_procedure(string period)
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, See));

        using var response = await client.GetAsync(Route + "/report?period=" + period);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(procedures.Calls);
    }

    [Theory]
    [InlineData(Access)]
    [InlineData(See)]
    public async Task Requires_both_permissions_for_filters_report_and_export(string permission)
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", permission));

        foreach (var path in new[] { "/filters", "/report?period=20262", "/export?period=20262" })
        {
            using var response = await client.GetAsync(Route + path);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        Assert.Empty(procedures.Calls);
    }

    private static WebApplicationFactory<Program> Create(Procedures procedures, TokenFactory tokens)
    {
        var settings = new AcademicPeriodSettings();
        settings.Initialize("20121");
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton(settings);
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });
    }

    private sealed class Procedures() : SadContextProcedures(new SadContext(new DbContextOptionsBuilder<SadContext>().Options))
    {
        public List<string?> Calls { get; } = [];

        public override Task<List<SpRecSeeRecordRequestPeriodResult>> SpRec_SAD_Periodos_Academicos_Listado_Solicitud_ActasAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecSeeRecordRequestPeriodResult>>([
                new() { Periodo = "20121" }, new() { Periodo = "20262" }, new() { Periodo = "20262" },
            ]);

        public override Task<List<SpRecSeePendingRecordsResult>> SpRec_Informe_SEE_ListadoBaseActasPendientesAsync(
            string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Calls.Add(periodo);
            return Task.FromResult<List<SpRecSeePendingRecordsResult>>([
                new()
                {
                    Periodo = periodo!, Cod_Catedra = "DOC100", Cod_Seccion = "01",
                    NombreCatedra = "Curso de prueba", CantidadPendiente = 4, CantidadNoPendiente = 8,
                },
            ]);
        }
    }
}
