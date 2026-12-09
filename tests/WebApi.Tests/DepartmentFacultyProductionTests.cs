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

public sealed class DepartmentFacultyProductionTests
{
    private const string Route = "/api/reports/accreditation/department-faculty-production";
    private const string Range = "?from=2022&to=2024&department=SINDEPARTAMENTO";
    private const string Module = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Accreditation = "PERMISSION_REPORT_VIEW_ACCREDITATION";

    [Fact]
    public async Task Report_and_excel_include_the_selected_department_and_legacy_totals()
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Module, Accreditation));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        var departments = filters.RootElement.GetProperty("data").GetProperty("departments");
        Assert.Equal(5, departments.GetArrayLength());
        Assert.Equal("DEPARTAMENTO", departments[0].GetProperty("value").GetString());
        Assert.Equal("SINDEPARTAMENTO", departments[1].GetProperty("value").GetString());

        using var json = JsonDocument.Parse(await client.GetStringAsync(Route + "/report" + Range));
        var report = json.RootElement.GetProperty("data");
        var headers = report.GetProperty("metrics").EnumerateArray().Select(value => value.GetString()).ToArray();
        Assert.Equal(20, headers.Length);
        Assert.Equal("Total PRJS", headers[3]);
        Assert.Equal("Total PIC", headers[15]);
        Assert.Equal("Total STICS", headers[19]);
        var rows = report.GetProperty("rows");
        Assert.Equal("2022", rows[0].GetProperty("year").GetString());
        Assert.Equal(6, rows[0].GetProperty("values")[3].GetInt64());
        var totals = report.GetProperty("totals").EnumerateArray().Select(value => value.GetInt64()).ToArray();
        Assert.Equal((10L, 21L, 21L), (totals[3], totals[15], totals[19]));
        Assert.Equal(("2022", "2024", "SINDEPARTAMENTO"), procedures.Received);

        using var export = await client.GetAsync(Route + "/export" + Range);
        export.EnsureSuccessStatusCode();
        Assert.True(export.Headers.CacheControl!.NoStore);
        using var archive = new ZipArchive(await export.Content.ReadAsStreamAsync());
        using var sheet = archive.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var footer = XDocument.Load(sheet).Descendants(ns + "row").Last().Elements(ns + "c").ToArray();
        Assert.Equal("Total", footer[0].Value);
        Assert.Equal(totals, footer.Skip(1).Select(cell => (long)cell.Element(ns + "v")!));
    }

    [Theory]
    [InlineData("from=2024&to=2022&department=DEPARTAMENTO")]
    [InlineData("from=2022&to=2024&department=%25")]
    [InlineData("from=2023&to=2024&department=DEPARTAMENTO")]
    public async Task Invalid_filters_do_not_call_the_report_procedure(string query)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Module, Accreditation));
        using var response = await client.GetAsync(Route + "/report?" + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(procedures.Received);
    }

    [Theory]
    [InlineData(Module)]
    [InlineData(Accreditation)]
    public async Task Endpoints_require_module_and_accreditation_permissions(string permission)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", permission));

        foreach (var path in new[] { "/filters", "/report" + Range, "/export" + Range })
        {
            using var response = await client.GetAsync(Route + path);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        Assert.Null(procedures.Received);
    }

    private static WebApplicationFactory<Program> Create(Procedures procedures, TokenFactory tokens) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });

    private sealed class Procedures() : SadContextProcedures(
        new SadContext(new DbContextOptionsBuilder<SadContext>().UseInMemoryDatabase("faculty-production").Options))
    {
        public (string?, string?, string?)? Received { get; private set; }

        public override Task<List<SpRecAccreditationYearResult>?> SpRec_AcreditacionAñosAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecAccreditationYearResult>?>([new() { Año = "2024" }, new() { Año = "2022" }]);

        public override Task<List<SpRecDepartmentFacultyProductionResult>?> SpRec_AcreditacionResumenXDepartamentoAsync(
            string? desde, string? hasta, string? departamento,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Received = (desde, hasta, departamento);
            return Task.FromResult<List<SpRecDepartmentFacultyProductionResult>?>([
                new() { Año = "2022 ", PrjIsi = 1, PrjNational = 2, PrjInternational = 3, Book = 4,
                    BookChapter = 2, OpinionColumn = 1, Others = 3, LearningPedagogicalResearch = 5,
                    ContributionsPractice = 6, DisciplineBasedResearch = 7 },
                new() { Año = "2024 ", PrjIsi = 4, Case = 1, ContributionsPractice = 3 },
            ]);
        }
    }
}
