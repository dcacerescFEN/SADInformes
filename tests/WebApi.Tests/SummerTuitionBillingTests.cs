using System.Globalization;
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

public sealed class SummerTuitionBillingTests
{
    private const string Route = "/api/reports/others/summer-tuition-billing";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Others = "PERMISSION_REPORT_VIEW_OTHER";
    private const string View = "PERMISSION_REPORT_VIEW_SUMMER_TUITION_BILLING";

    [Fact]
    public async Task Loads_legacy_summer_periods_and_preserves_billing_columns_and_excel_types()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/periods"));
        var catalog = filters.RootElement.GetProperty("data");
        Assert.Equal("20260", catalog.GetProperty("defaultPeriod").GetString());
        Assert.Equal("Verano 2026", catalog.GetProperty("periods")[0].GetProperty("text").GetString());
        Assert.Equal(((DateTime.Today.Year - 2).ToString(CultureInfo.InvariantCulture) + "0", "SEMESTRAL", "SI", 0, "NO"),
            procedures.CatalogArguments);
        Assert.Empty(procedures.ReportPeriods);

        using var report = JsonDocument.Parse(await client.GetStringAsync(Route + "/report?period=20260"));
        var row = report.RootElement.GetProperty("data").GetProperty("rows")[0];
        Assert.Equal("00123", row.GetProperty("costCenter").GetString());
        Assert.Equal(25000, row.GetProperty("amount").GetInt32());
        Assert.False(row.TryGetProperty("studentCode", out _));

        using var response = await client.GetAsync(Route + "/export?period=20260");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl!.NoStore);
        Assert.Contains("Verano 20260.xlsx", response.Content.Headers.ContentDisposition!.FileNameStar);
        Assert.Equal(["20260", "20260"], procedures.ReportPeriods);
        using var workbook = new ZipArchive(await response.Content.ReadAsStreamAsync());
        using var stream = workbook.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        var detail = XDocument.Load(stream);
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        XElement Cell(string address) =>
            detail.Descendants(ns + "c").Single(cell => (string?)cell.Attribute("r") == address);

        Assert.Equal("Centro de Costos", Cell("K1").Value);
        Assert.Equal("00123", Cell("K2").Value);
        Assert.Equal("inlineStr", (string?)Cell("K2").Attribute("t"));
        Assert.Equal("25000", Cell("L2").Element(ns + "v")?.Value);
        Assert.Equal("00077", Cell("O2").Value);
        Assert.Equal("inlineStr", (string?)Cell("O2").Attribute("t"));
        Assert.DoesNotContain("private-student-code", detail.ToString());
    }

    [Fact]
    public async Task Requires_the_report_permission_and_rejects_periods_outside_the_catalog()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others));

        foreach (var path in new[] { "/periods", "/report?period=20260", "/export?period=20260" })
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Route + path)).StatusCode);
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Route + "/periods")).StatusCode);

        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Route + "/report?period=20262")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Route + "/export")).StatusCode);
        Assert.Empty(procedures.ReportPeriods);

        using var empty = JsonDocument.Parse(await client.GetStringAsync(Route + "/report?period=20250"));
        Assert.Empty(empty.RootElement.GetProperty("data").GetProperty("rows").EnumerateArray());
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Route + "/export?period=20250")).StatusCode);

        procedures.Unavailable = true;
        using var failure = await client.GetAsync(Route + "/report?period=20260");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, failure.StatusCode);
        Assert.DoesNotContain("database internals", await failure.Content.ReadAsStringAsync());
    }

    private static WebApplicationFactory<Program> Create(Procedures procedures, TokenFactory tokens) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConfigureSite:ApplicationName"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });

    private sealed class Procedures() : SadContextProcedures(new SadContext(new DbContextOptionsBuilder<SadContext>().Options))
    {
        public (string? Limit, string? Type, string? Extraordinary, int? IncludeFuture, string? WithAll) CatalogArguments { get; private set; }
        public List<string?> ReportPeriods { get; } = [];
        public bool Unavailable { get; set; }

        public override Task<List<SpRecPeriodosAcademicosIntegralResult>?> SpRec_PeriodosAcademicosIntegralAsync(
            string? limite, string? tipo, string? periodoExtraordinario, int? incluirTodosLosPeriodos, string? conTodos,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            CatalogArguments = (limite, tipo, periodoExtraordinario, incluirTodosLosPeriodos, conTodos);
            return Task.FromResult<List<SpRecPeriodosAcademicosIntegralResult>?>([
                new() { Periodo = "20250", PeriodoLargo = "Verano 2025" },
                new() { Periodo = "20260 ", PeriodoLargo = "Verano 2026" },
            ]);
        }

        public override Task<List<SpRecFacturacionArancelVeranoResult>> SpRec_FacturacionArancelVeranoAsync(
            string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            ReportPeriods.Add(periodo);
            if (Unavailable) throw new InvalidOperationException("database internals");
            if (periodo == "20250") return Task.FromResult<List<SpRecFacturacionArancelVeranoResult>>([]);

            return Task.FromResult<List<SpRecFacturacionArancelVeranoResult>>([
                new()
                {
                    Rut = "001-2", Nombre = "Alumno", Numero = "", CentroCostos = "00123",
                    Monto = 25000, CodAutorizacion = "00077", MontoTransferencia = 0,
                    Cod_Alumno = "private-student-code",
                },
            ]);
        }
    }
}
