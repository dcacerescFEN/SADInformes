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

public sealed class TeachingLoadTests
{
    private const string Route = "/api/reports/teaching-management/teaching-load";
    private const string Filters = "?from=20240&to=20241&department=ECONOMIA&hours=22";
    private const string Allowed = "TEACHER_ONE";
    private const string Excluded = "EXCLUDED_TEACHER";

    [Fact]
    public async Task Report_and_export_use_the_same_rank_filters_and_summary()
    {
        using var tokens = new TokenFactory();
        var data = new Procedures();
        using var host = CreateHost(tokens, data);
        using var client = AuthorizedClient(host, tokens);

        var filters = await client.GetFromJsonAsync<JsonElement>(Route + "/filters");
        Assert.Equal("ECONOMIA", Assert.Single(filters.GetProperty("data").GetProperty("departments").EnumerateArray())
            .GetProperty("value").GetString());
        Assert.Equal("usuario", data.QueriedUser);

        const string query = Filters + "&ranks=ordinary-full";
        var report = await client.GetFromJsonAsync<JsonElement>(Route + "/report" + query);
        var result = report.GetProperty("data");
        var row = Assert.Single(result.GetProperty("rows").EnumerateArray());
        Assert.Equal(Allowed, row.GetProperty("teacher").GetString());
        Assert.Equal(22, row.GetProperty("hours").GetInt32());
        Assert.Equal(6, row.GetProperty("publications").GetInt32());
        Assert.Equal(2.5, result.GetProperty("schools")[0].GetProperty("load").GetDouble());
        Assert.Equal(1.5, result.GetProperty("schools")[1].GetProperty("outsideLoad").GetDouble());
        Assert.Equal(1m, result.GetProperty("accreditationRatio").GetDecimal());
        Assert.Equal(1m, result.GetProperty("rankedProfessorRatio").GetDecimal());

        using var response = await client.GetAsync(Route + "/export" + query);
        response.EnsureSuccessStatusCode();
        using var zip = new ZipArchive(await response.Content.ReadAsStreamAsync());
        using var sheet = new StreamReader(zip.GetEntry("xl/worksheets/sheet1.xml")!.Open());
        var xml = await sheet.ReadToEndAsync();
        Assert.Contains(Allowed, xml);
        Assert.DoesNotContain(Excluded, xml);
        Assert.Equal(2, data.ReportCalls.Count);
        Assert.All(data.ReportCalls, call => Assert.Equal(("20240", "20241", "ECONOMIA", 22), call));
    }

    [Fact]
    public async Task Unlisted_departments_cannot_be_queried_or_exported()
    {
        using var tokens = new TokenFactory();
        var data = new Procedures();
        using var host = CreateHost(tokens, data);
        using var client = AuthorizedClient(host, tokens);

        var restricted = Filters.Replace("ECONOMIA", "TODOS");
        foreach (var suffix in new[] { "/report", "/export" })
        {
            using var response = await client.GetAsync(Route + suffix + restricted);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        Assert.Equal("usuario", data.QueriedUser);
        Assert.Empty(data.ReportCalls);
    }

    [Fact]
    public async Task No_matching_rows_leaves_ratios_undefined()
    {
        using var tokens = new TokenFactory();
        using var host = CreateHost(tokens, new Procedures());
        using var client = AuthorizedClient(host, tokens);

        var report = await client.GetFromJsonAsync<JsonElement>(Route + "/report" + Filters + "&ranks=teaching");
        var result = report.GetProperty("data");
        Assert.Empty(result.GetProperty("rows").EnumerateArray());
        Assert.Equal(0, result.GetProperty("schools")[0].GetProperty("load").GetDouble());
        Assert.Equal(JsonValueKind.Null, result.GetProperty("accreditationRatio").ValueKind);
        Assert.Equal(JsonValueKind.Null, result.GetProperty("rankedProfessorRatio").ValueKind);
    }

    private static HttpClient AuthorizedClient(WebApplicationFactory<Program> host, TokenFactory tokens)
    {
        var client = host.CreateClient();
        client.SetBearer(tokens.CreateTokenWithUser("SADInformes", "usuario@fen",
            "PERMISSION_" + Permission.REPORT_ACCESS, "PERMISSION_" + Permission.REPORT_VIEW_TEACHING_MANAGEMENT));
        return client;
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
                tokens.UseClient(services, "SADInformes");
            });
        });

    private sealed class Procedures() : SadContextProcedures(new SadContext(new DbContextOptions<SadContext>()))
    {
        public string? QueriedUser { get; private set; }
        public List<(string? From, string? To, string? Department, int? Hours)> ReportCalls { get; } = [];

        public override Task<List<SpRecPeriodosAcademicosProgramacionResult>?> SpRec_PeriodosAcademicosProgramacionAsync(
            string? limite, int? modo, string? conTodos, string? tipo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecPeriodosAcademicosProgramacionResult>?>(
                [new() { Periodo = "20241", PeriodoLargo = "Primer semestre 2024" }]);

        public override Task<List<SpRecDocentesDepartamentosSinDecanatoResult>?> SpRec_DocentesDepartamentosSinDecanatoAsync(
            string? incluirTodos, string? usuario, OutputParameter<int>? returnValue = null,
            CancellationToken? cancellationToken = default)
        {
            QueriedUser = usuario;
            return Task.FromResult<List<SpRecDocentesDepartamentosSinDecanatoResult>?>(
                [new() { Departamento = "ECONOMIA", Sigla = "Economía (DECON)" }]);
        }

        public override Task<List<SpRecDocentesCargasResult>?> SpRec_Docentes_CargasAsync(
            string? desde, string? hasta, string? departamento, int? horas,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            ReportCalls.Add((desde, hasta, departamento, horas));
            return Task.FromResult<List<SpRecDocentesCargasResult>?>(
            [
                new()
                {
                    Nombre_Profesor = Allowed, Departamento = "DECON", Categoria = "ORDINARIA",
                    Nombramiento = "PROFESOR TITULAR", Horas = 22, AQ_PQ = "AQ", CCAPregrado = 2.5,
                    CFCAPostgradoFull = 1.5, PrjIsi = 1, PrjInternationalNonIsi = 2, OCI = 3,
                },
                new()
                {
                    Nombre_Profesor = Excluded, Categoria = "ADJUNTA", Nombramiento = "PROFESOR ADJUNTO",
                    Horas = 30, AQ_PQ = "O", CCAPregrado = 8,
                },
            ]);
        }
    }
}
