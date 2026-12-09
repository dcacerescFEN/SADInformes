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

public sealed class UndergraduateProfessorTests
{
    private const string Nexo = "/api/reports/nexocomunicacion/undergraduate-professors";
    private const string See = "/api/reports/see/undergraduate-professors";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string NexoPermission = "PERMISSION_REPORT_VIEW_NEXOCOMUNICACION";
    private const string SeePermission = "PERMISSION_REPORT_VIEW_SEE";

    [Theory]
    [InlineData(Nexo, NexoPermission, See)]
    [InlineData(See, SeePermission, Nexo)]
    public async Task Each_section_authorizes_its_own_endpoints_and_preserves_the_workbook(
        string route, string permission, string otherRoute)
    {
        using var tokens = new TokenFactory();
        using var context = await CreateContext();
        var procedures = new Procedures(context);
        using var host = Create(context, procedures, tokens, "20261");
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, permission));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(route + "/filters"));
        var data = filters.RootElement.GetProperty("data");
        Assert.Equal("20261", data.GetProperty("defaultPeriod").GetString());
        Assert.Equal(new[] { "20262", "20261" },
            data.GetProperty("periods").EnumerateArray().Select(value => value.GetString()));

        using var report = await client.GetAsync(route + "/report?period=20261");
        report.EnsureSuccessStatusCode();
        Assert.True(report.Headers.CacheControl!.NoStore);
        using var details = JsonDocument.Parse(await report.Content.ReadAsStringAsync());
        Assert.Equal("DOC100", details.RootElement.GetProperty("data").GetProperty("rows")[0]
            .GetProperty("courseCode").GetString());

        using var export = await client.GetAsync(route + "/export?period=20261");
        export.EnsureSuccessStatusCode();
        Assert.True(export.Headers.CacheControl!.NoStore);
        Assert.Equal("Listado.xlsx", export.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        using var zip = new ZipArchive(await export.Content.ReadAsStreamAsync());
        using var sheet = zip.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        var xml = XDocument.Load(sheet);
        XNamespace spreadsheet = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        Assert.Equal(10, xml.Descendants(spreadsheet + "row").First().Elements().Count());
        Assert.Contains(xml.Descendants(spreadsheet + "t"), cell => cell.Value == "=texto");
        Assert.Empty(xml.Descendants(spreadsheet + "f"));

        foreach (var path in new[] { "/filters", "/report?period=20261", "/export?period=20261" })
        {
            using var forbidden = await client.GetAsync(otherRoute + path);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }
        Assert.Equal(new[] { "20261", "20261" }, procedures.Calls);
    }

    [Fact]
    public async Task Uses_an_active_undergraduate_period_when_the_configured_period_is_invalid()
    {
        using var tokens = new TokenFactory();
        using var context = await CreateContext();
        var procedures = new Procedures(context);
        using var host = Create(context, procedures, tokens, "2026A");
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, NexoPermission));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Nexo + "/filters"));
        Assert.Equal("20262", filters.RootElement.GetProperty("data").GetProperty("defaultPeriod").GetString());
        using var report = await client.GetAsync(Nexo + "/report?period=2026A");
        using var export = await client.GetAsync(Nexo + "/export?period=202620");
        Assert.Equal(HttpStatusCode.BadRequest, report.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, export.StatusCode);
        Assert.Empty(procedures.Calls);
    }

    private static async Task<SadContext> CreateContext()
    {
        var context = new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        context.PeriodosAcademicos.AddRange(
            new PeriodoAcademico { Periodo = "20261", Escuela = "PREGRADO" },
            new PeriodoAcademico
            {
                Periodo = "20262", Escuela = "PREGRADO",
                InicioPeriodo = DateTime.Today.AddDays(-1), FinPeriodo = DateTime.Today.AddDays(1),
            },
            new PeriodoAcademico { Periodo = "2026A", Escuela = "POSTGRADO" });
        await context.SaveChangesAsync();
        return context;
    }

    private static WebApplicationFactory<Program> Create(
        SadContext context, Procedures procedures, TokenFactory tokens, string defaultPeriod)
    {
        var settings = new AcademicPeriodSettings();
        settings.Initialize(defaultPeriod);
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton(settings);
                services.AddSingleton<ISadContext>(context);
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });
    }

    private sealed class Procedures(SadContext context) : SadContextProcedures(context)
    {
        public List<string?> Calls { get; } = [];

        public override Task<List<SpRecUndergraduateProfessorsResult>?> SpRec_Informe_NexoComunicacion_ProfesoresPregradoAsync(
            string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Calls.Add(periodo);
            return Task.FromResult<List<SpRecUndergraduateProfessorsResult>?>([
                new()
                {
                    Nombre1 = "=texto", Nombre2 = "", Apellido1 = "Pérez", Apellido2 = "",
                    Email_Personal = "", Catedra = "DOC100", Cod_Seccion = "01", Tipo_Alumno = "",
                },
            ]);
        }
    }
}
