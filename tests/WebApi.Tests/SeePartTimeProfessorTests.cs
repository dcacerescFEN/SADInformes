using System.IO.Compression;
using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using Application.Common.Interfaces;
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

public sealed class SeePartTimeProfessorTests
{
    private const string Route = "/api/reports/see/part-time-professors";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string See = "PERMISSION_REPORT_VIEW_SEE";

    [Fact]
    public async Task Uses_the_current_semester_and_exports_the_legacy_columns_as_text()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens, "20262");
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, See));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        var catalog = filters.RootElement.GetProperty("data");
        Assert.Equal("20262", catalog.GetProperty("defaultPeriod").GetString());
        Assert.Equal("Primavera 2026", catalog.GetProperty("periods")[0].GetProperty("text").GetString());
        Assert.Equal(("PERÍODO", "PREGRADO", "19000"), procedures.CatalogArguments);

        using var report = JsonDocument.Parse(await client.GetStringAsync(Route + "/report?period=20262"));
        var row = report.RootElement.GetProperty("data").GetProperty("rows")[0];
        Assert.Equal("0001", row.GetProperty("personCode").GetString());
        Assert.Equal("docente@example.test", row.GetProperty("personalEmail").GetString());

        using var export = await client.GetAsync(Route + "/export?period=20262");
        export.EnsureSuccessStatusCode();
        Assert.True(export.Headers.CacheControl!.NoStore);
        Assert.Contains("ProfesoresPartTime-20262.xlsx", export.Content.Headers.ContentDisposition!.FileName);
        Assert.Equal(["20262", "20262"], procedures.ReportPeriods);
        using var workbook = new ZipArchive(await export.Content.ReadAsStreamAsync());
        using var sheet = workbook.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        var document = XDocument.Load(sheet);
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var rows = document.Descendants(ns + "row").ToArray();
        Assert.Equal(["Cod_Persona", "Nombre1", "Nombre2", "Apellido1", "Apellido2", "MailFEN", "MailPersonal"],
            rows[0].Elements(ns + "c").Select(cell => cell.Value));
        var code = rows[1].Elements(ns + "c").First();
        Assert.Equal("inlineStr", (string?)code.Attribute("t"));
        Assert.Equal("0001", code.Value);
    }

    [Fact]
    public async Task Requires_SEE_permission_and_only_queries_catalog_periods()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens, "2026F");
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, "PERMISSION_REPORT_VIEW_CEREMONY"));
        foreach (var path in new[] { "/filters", "/report?period=20262", "/export?period=20262" })
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Route + path)).StatusCode);

        client.SetBearer(tokens.CreateToken("SADInformes", Access, See));
        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        Assert.Equal(JsonValueKind.Null, filters.RootElement.GetProperty("data").GetProperty("defaultPeriod").ValueKind);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Route + "/report?period=2026F")).StatusCode);
        Assert.Empty(procedures.ReportPeriods);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Route + "/export?period=20261")).StatusCode);
    }

    private static WebApplicationFactory<Program> Create(Procedures procedures, TokenFactory tokens, string defaultPeriod) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConfigureSite:ApplicationName"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<IAcademicPeriodSettings>(new FixedAcademicPeriodSettings(defaultPeriod));
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });

    private sealed class Procedures() : SadContextProcedures(new SadContext(new DbContextOptionsBuilder<SadContext>().Options))
    {
        public (string? Type, string? School, string? Limit) CatalogArguments { get; private set; }
        public List<string?> ReportPeriods { get; } = [];

        public override Task<List<SpRecPeriodosAcademicosXTipoResult>?> SpRec_PeriodosAcademicosXTipoAsync(
            string? tipo, string? escuela, string? limite, OutputParameter<int>? returnValue = null,
            CancellationToken? cancellationToken = default)
        {
            CatalogArguments = (tipo, escuela, limite);
            return Task.FromResult<List<SpRecPeriodosAcademicosXTipoResult>?>([
                new() { Periodo = "20262", PeriodoLargo = "Primavera 2026" },
                new() { Periodo = "20261", PeriodoLargo = "Otoño 2026" },
            ]);
        }

        public override Task<List<SpRecProfesoresPartTimeResult>> SpRec_ProfeSores_PartTimeAsync(
            string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            ReportPeriods.Add(periodo);
            return Task.FromResult<List<SpRecProfesoresPartTimeResult>>(periodo == "20261" ? [] : [
                new()
                {
                    Cod_Persona = "0001", Nombre1 = "Docente", Nombre2 = "", Apellido1 = "Ejemplo",
                    Apellido2 = "", MailFEN = "docente@fen.uchile.cl", MailPersonal = "docente@example.test",
                },
            ]);
        }
    }
}
