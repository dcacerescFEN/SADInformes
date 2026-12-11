using System.IO.Compression;
using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using Application.Common.Interfaces;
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

public sealed class StudentAthleteTests
{
    private const string Route = "/api/reports/others/student-athletes";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string View = "PERMISSION_REPORT_VIEW_STUDENT_ATHLETES";
    private const string AcademicRoute = "/api/reports/others/student-athletes-academic";
    private const string AcademicView = "PERMISSION_REPORT_VIEW_STUDENT_ATHLETES_ACADEMIC";

    [Fact]
    public async Task Academic_report_requires_its_own_permission_and_exports_numeric_indicators()
    {
        using var tokens = new TokenFactory();
        await using var context = await CreateContext();
        var procedures = new Procedures(context);
        using var host = Create(context, procedures, tokens, "20262");
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));
        foreach (var path in new[] { "/filters", "/report?period=20262", "/export?period=20262" })
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(AcademicRoute + path)).StatusCode);

        client.SetBearer(tokens.CreateToken("SADInformes", Access, AcademicView));
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Route + "/filters")).StatusCode);
        using var filters = JsonDocument.Parse(await client.GetStringAsync(AcademicRoute + "/filters"));
        Assert.Equal("20262", filters.RootElement.GetProperty("data").GetProperty("defaultPeriod").GetString());
        Assert.Equal(HttpStatusCode.BadRequest,
            (await client.GetAsync(AcademicRoute + "/report?period=20262&disciplineId=2")).StatusCode);
        Assert.Empty(procedures.AcademicCalls);

        using var report = JsonDocument.Parse(await client.GetStringAsync(AcademicRoute + "/report?period=20262"));
        var data = report.RootElement.GetProperty("data");
        Assert.Equal(1, data.GetProperty("uniqueStudents").GetInt32());
        var rows = data.GetProperty("rows");
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal("001", rows[0].GetProperty("athlete").GetProperty("studentCode").GetString());
        Assert.Equal(5, rows[0].GetProperty("failedCredits").GetInt32());

        using var response = await client.GetAsync(AcademicRoute + "/export?period=20262&disciplineId=1");
        response.EnsureSuccessStatusCode();
        Assert.Contains("AlumnosDeportistasAcademicos-20262-Atletismo.xlsx", response.Content.Headers.ContentDisposition!.FileName);
        Assert.Equal(("20262", (int?)null), procedures.AcademicCalls[0]);
        Assert.Equal(("20262", (int?)1), procedures.AcademicCalls[1]);
        Assert.Empty(procedures.Calls);
        using var xlsx = new ZipArchive(await response.Content.ReadAsStreamAsync());
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var workbook = ReadPart(xlsx, "xl/workbook.xml");
        Assert.Equal(["Resumen", "DeportistasAcademicos"], workbook.Descendants(ns + "sheet").Select(sheet => (string?)sheet.Attribute("name")));
        var detail = ReadPart(xlsx, "xl/worksheets/sheet2.xml");
        var summary = ReadPart(xlsx, "xl/worksheets/sheet1.xml");
        Assert.Equal("001", detail.Descendants(ns + "c").Single(cell => (string?)cell.Attribute("r") == "E2").Value);
        Assert.Equal("20", detail.Descendants(ns + "c").Single(cell => (string?)cell.Attribute("r") == "K2").Element(ns + "v")?.Value);
        Assert.Equal("5", summary.Descendants(ns + "c").Single(cell => (string?)cell.Attribute("r") == "B9").Element(ns + "v")?.Value);
    }

    [Fact]
    public void Academic_ef_mapping_includes_the_student_and_academic_SQL_aliases()
    {
        using var context = new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseSqlServer("Server=localhost;Database=Sad").Options);
        var sql = context.Database.SqlQueryRaw<SpRecInformeAlumnosDeportistasAcademicoResult>("SELECT 1")
            .Select(row => new { row.StudentCode, row.LoadedCredits, row.PermanenceRequests })
            .ToQueryString();
        Assert.Contains("[Código Estudiante]", sql);
        Assert.Contains("[Créditos en Carga]", sql);
        Assert.Contains("[Solicitudes de Permanencia]", sql);
    }

    [Fact]
    public async Task Filters_and_export_preserve_report_semantics_and_work_without_general_others_permission()
    {
        using var tokens = new TokenFactory();
        await using var context = await CreateContext();
        var procedures = new Procedures(context);
        using var host = Create(context, procedures, tokens, "20262");
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        var catalog = filters.RootElement.GetProperty("data");
        Assert.Equal("20262", catalog.GetProperty("defaultPeriod").GetString());
        Assert.Single(catalog.GetProperty("disciplines").EnumerateArray());

        using var report = JsonDocument.Parse(await client.GetStringAsync(Route + "/report?period=20262"));
        Assert.Equal(("20262", (int?)null), Assert.Single(procedures.Calls));
        var data = report.RootElement.GetProperty("data");
        Assert.Equal(2, data.GetProperty("rows").GetArrayLength());
        Assert.Equal(1, data.GetProperty("uniqueStudents").GetInt32());

        using var response = await client.GetAsync(Route + "/export?period=20262&disciplineId=1");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl!.NoStore);
        Assert.Contains("AlumnosDeportistas-20262-Atletismo.xlsx", response.Content.Headers.ContentDisposition!.FileName);
        Assert.Equal(("20262", (int?)1), procedures.Calls[1]);

        using var xlsx = new ZipArchive(await response.Content.ReadAsStreamAsync());
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var workbook = ReadPart(xlsx, "xl/workbook.xml");
        Assert.Equal(["Resumen", "Deportistas"], workbook.Descendants(ns + "sheet").Select(sheet => (string?)sheet.Attribute("name")));
        var details = ReadPart(xlsx, "xl/worksheets/sheet2.xml");
        var studentCode = details.Descendants(ns + "c").Single(cell => (string?)cell.Attribute("r") == "E2");
        Assert.Equal("inlineStr", (string?)studentCode.Attribute("t"));
        Assert.Equal("001", studentCode.Value);
        Assert.Equal("A1:J2", (string?)details.Descendants(ns + "autoFilter").Single().Attribute("ref"));
    }

    [Fact]
    public async Task Rejects_invalid_filters_and_permissions_and_handles_empty_and_unavailable_reports()
    {
        using var tokens = new TokenFactory();
        await using var context = await CreateContext();
        var procedures = new Procedures(context);
        using var host = Create(context, procedures, tokens, "19001");
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access));

        foreach (var path in new[] { "/filters", "/report?period=20262", "/export?period=20262" })
            Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Route + path)).StatusCode);

        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));
        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        Assert.Equal(JsonValueKind.Null, filters.RootElement.GetProperty("data").GetProperty("defaultPeriod").ValueKind);

        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Route + "/report?period=19001")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Route + "/report?period=20262&disciplineId=2")).StatusCode);
        Assert.Empty(procedures.Calls);

        using var empty = JsonDocument.Parse(await client.GetStringAsync(Route + "/report?period=20270"));
        Assert.Empty(empty.RootElement.GetProperty("data").GetProperty("rows").EnumerateArray());
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(Route + "/export?period=20270")).StatusCode);

        procedures.Unavailable = true;
        using var failure = await client.GetAsync(Route + "/report?period=20262");
        Assert.Equal(HttpStatusCode.ServiceUnavailable, failure.StatusCode);
        Assert.DoesNotContain("database internals", await failure.Content.ReadAsStringAsync());
    }

    private static XDocument ReadPart(ZipArchive workbook, string name)
    {
        using var stream = workbook.GetEntry(name)!.Open();
        return XDocument.Load(stream);
    }

    private static async Task<SadContext> CreateContext()
    {
        var context = new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        context.PeriodosAcademicos.AddRange(
            new PeriodoAcademico { Periodo = "20262", Escuela = "PREGRADO" },
            new PeriodoAcademico { Periodo = "20270", Escuela = "PREGRADO" });
        context.DisciplinasDeportivas.AddRange(
            new DisciplinaDeportiva { DisciplinaId = 1, Nombre = "Atletismo", Activo = true },
            new DisciplinaDeportiva { DisciplinaId = 2, Nombre = "Disciplina inactiva" });
        await context.SaveChangesAsync();
        return context;
    }

    private static WebApplicationFactory<Program> Create(
        SadContext context, Procedures procedures, TokenFactory tokens, string defaultPeriod)
    {
        var settings = new FixedAcademicPeriodSettings(defaultPeriod);
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:AppConfig"] = "",
                    ["ConfigureSite:ApplicationName"] = "",
                }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<IAcademicPeriodSettings>(settings);
                services.AddSingleton<ISadContext>(context);
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });
    }

    private sealed class Procedures(SadContext context) : SadContextProcedures(context)
    {
        public List<(string? Period, int? Discipline)> Calls { get; } = [];
        public List<(string? Period, int? Discipline)> AcademicCalls { get; } = [];
        public bool Unavailable { get; set; }

        public override Task<List<SpRecInformeAlumnosDeportistasAcademicoResult>> SpRec_InformeAlumnosDeportistasAcademicoAsync(
            string? periodo, int? disciplinaId, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            AcademicCalls.Add((periodo, disciplinaId));
            var atletismo = new SpRecInformeAlumnosDeportistasAcademicoResult
            {
                Rut = "001-2", StudentCode = "001", Sport = "Atletismo",
                LoadedCredits = 20, PassedCredits = 15, FailedCredits = 5, RepeatedCourses = 1, PermanenceRequests = 2,
            };
            return Task.FromResult<List<SpRecInformeAlumnosDeportistasAcademicoResult>>(disciplinaId.HasValue
                ? [atletismo]
                : [atletismo, new() { Rut = "001-2", StudentCode = "001", Sport = "Natación" }]);
        }

        public override Task<List<SpRecInformeAlumnosDeportistasResult>> SpRec_InformeAlumnosDeportistasAsync(
            string? periodo, int? disciplinaId, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Calls.Add((periodo, disciplinaId));
            if (Unavailable) throw new InvalidOperationException("database internals");
            if (periodo == "20270") return Task.FromResult<List<SpRecInformeAlumnosDeportistasResult>>([]);

            var atletismo = new SpRecInformeAlumnosDeportistasResult { Rut = "001-2", StudentCode = "001", Sport = "Atletismo" };
            return Task.FromResult<List<SpRecInformeAlumnosDeportistasResult>>(disciplinaId.HasValue
                ? [atletismo]
                : [atletismo, new() { Rut = "001-2", StudentCode = "001", Sport = "Natación" }]);
        }
    }
}
