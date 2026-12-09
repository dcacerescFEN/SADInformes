using System.IO.Compression;
using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using Application.Common.Interfaces;
using Application.Common.Settings;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Domain.Entities.Sad.Tables.dbo;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class RecordRequestBaseTests
{
    private const string Route = "/api/reports/see/record-request-base";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string See = "PERMISSION_REPORT_VIEW_SEE";

    [Fact]
    public async Task Lists_only_eligible_periods_and_exports_both_exam_date_columns()
    {
        using var tokens = new TokenFactory();
        await using var sad = await CreateSad();
        var procedures = new Procedures(sad);
        using var host = Create(sad, procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, See));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        var data = filters.RootElement.GetProperty("data");
        Assert.Equal("20140", data.GetProperty("defaultPeriod").GetString());
        Assert.Equal(new[] { "20262", "20140" }, data.GetProperty("periods").EnumerateArray().Select(value => value.GetString()));

        using var response = await client.GetAsync(Route + "/report?period=20262");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl!.NoStore);
        using var report = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var row = report.RootElement.GetProperty("data").GetProperty("rows")[0];
        Assert.Equal("SIN EXAMEN", row.GetProperty("examDate").GetString());
        Assert.Equal("", row.GetProperty("manualExamDate").GetString());
        Assert.Equal("", row.GetProperty("deadline").GetString());
        Assert.Equal(4, row.GetProperty("pendingCount").GetInt32());

        using var export = await client.GetAsync(Route + "/export?period=20262");
        export.EnsureSuccessStatusCode();
        Assert.True(export.Headers.CacheControl!.NoStore);
        Assert.Equal("Listado.xlsx", export.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        using var zip = new ZipArchive(await export.Content.ReadAsStreamAsync());
        using var sheet = zip.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        var xml = XDocument.Load(sheet);
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var headers = xml.Descendants(ns + "row").First().Descendants(ns + "t").Select(cell => cell.Value).ToArray();
        Assert.Equal(12, headers.Length);
        Assert.Equal(new[] { "FechaExamen", "FechaExamenManual", "FechaTope" }, headers[4..7]);
        Assert.Equal("4", xml.Descendants(ns + "c").Single(cell => (string?)cell.Attribute("r") == "I2").Element(ns + "v")?.Value);
        Assert.Equal(new[] { "20262", "20262" }, procedures.Calls);
    }

    [Theory]
    [InlineData("20132")]
    [InlineData("2026A")]
    [InlineData("202621")]
    public async Task Rejects_periods_outside_the_legacy_catalog_before_running_the_procedure(string period)
    {
        using var tokens = new TokenFactory();
        await using var sad = await CreateSad();
        var procedures = new Procedures(sad);
        using var host = Create(sad, procedures, tokens);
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
        await using var sad = await CreateSad();
        var procedures = new Procedures(sad);
        using var host = Create(sad, procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", permission));

        foreach (var path in new[] { "/filters", "/report?period=20262", "/export?period=20262" })
        {
            using var response = await client.GetAsync(Route + path);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        Assert.Empty(procedures.Calls);
    }

    private static async Task<SadContext> CreateSad()
    {
        var context = new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        context.PeriodosAcademicos.AddRange(
            new PeriodoAcademico { Periodo = "20132", Escuela = "PREGRADO" },
            new PeriodoAcademico { Periodo = "20140", Escuela = "PREGRADO" },
            new PeriodoAcademico { Periodo = "20262", Escuela = "PREGRADO" },
            new PeriodoAcademico { Periodo = "2026A", Escuela = "POSTGRADO" });
        await context.SaveChangesAsync();
        return context;
    }

    private static WebApplicationFactory<Program> Create(SadContext sad, Procedures procedures, TokenFactory tokens)
    {
        var settings = new AcademicPeriodSettings();
        settings.Initialize("20140");
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton(settings);
                services.AddSingleton<ISadContext>(sad);
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });
    }

    private sealed class Procedures(SadContext sad) : SadContextProcedures(sad)
    {
        public List<string?> Calls { get; } = [];

        public override Task<List<SpRecSeeRecordRequestBaseResult>> SpRec_Informe_SEE_ListadoBaseActasAsync(
            string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Calls.Add(periodo);
            return Task.FromResult<List<SpRecSeeRecordRequestBaseResult>>([
                new()
                {
                    Periodo = periodo!, Cod_Catedra = "DOC100", Cod_Seccion = "01",
                    FechaExamen = "SIN EXAMEN", FechaExamenManual = "", FechaTope = "",
                    Cantidad = 12, Pendientes = 4, CorreoFen = "", CorreoPersonal = "",
                },
            ]);
        }
    }
}
