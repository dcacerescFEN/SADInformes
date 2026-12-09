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

public sealed class DepartmentPublicationsTests
{
    private const string Route = "/api/reports/accreditation/department-publications";
    private const string Range = "?from=2022&to=2024";
    private const string Module = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Accreditation = "PERMISSION_REPORT_VIEW_ACCREDITATION";
    private const string Publications = "PERMISSION_REPORT_VIEW_DEPARTMENT_PUBLICATIONS";

    [Fact]
    public async Task Report_and_excel_preserve_department_order_and_numeric_totals()
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Module, Accreditation, Publications));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        Assert.Equal(new[] { "2024", "2022" }, filters.RootElement.GetProperty("data").GetProperty("years")
            .EnumerateArray().Select(year => year.GetString()));

        using var json = JsonDocument.Parse(await client.GetStringAsync(Route + "/report" + Range));
        var report = json.RootElement.GetProperty("data");
        Assert.Equal(new[] { "Administración", "DCS", "Economía", "FEN" },
            report.GetProperty("departments").EnumerateArray().Select(value => value.GetString()));
        var totals = report.GetProperty("totals").EnumerateArray().Select(value => value.GetInt64()).ToArray();
        Assert.Equal(20, totals.Length);
        Assert.Equal((7L, 4L, 6L, 13L), (totals[0], totals[5], totals[10], totals[19]));
        Assert.Equal(("2022", "2024"), procedures.Received);

        using var export = await client.GetAsync(Route + "/export" + Range);
        export.EnsureSuccessStatusCode();
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", export.Content.Headers.ContentType!.MediaType);
        using var archive = new ZipArchive(await export.Content.ReadAsStreamAsync());
        using var sheet = archive.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var rows = XDocument.Load(sheet).Descendants(ns + "row").ToArray();
        Assert.Equal(4, rows.Length);
        Assert.Equal("Año", rows[0].Elements(ns + "c").First().Value);
        var footer = rows[^1].Elements(ns + "c").ToArray();
        Assert.Equal("Total", footer[0].Value);
        Assert.Equal(totals, footer.Skip(1).Select(cell => (long)cell.Element(ns + "v")!));
    }

    [Theory]
    [InlineData("from=2024&to=2022")]
    [InlineData("from=2020&to=2024")]
    [InlineData("from=22&to=2024")]
    public async Task Invalid_ranges_do_not_call_the_publications_procedure(string query)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Module, Accreditation, Publications));

        foreach (var action in new[] { "report", "export" })
        {
            using var response = await client.GetAsync(Route + "/" + action + "?" + query);
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
        Assert.Null(procedures.Received);
    }

    [Theory]
    [InlineData(Module, Accreditation)]
    [InlineData(Module, Publications)]
    [InlineData(Accreditation, Publications)]
    public async Task Every_endpoint_requires_all_three_permissions(string first, string second)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", first, second));

        foreach (var action in new[] { "/filters", "/report" + Range, "/export" + Range })
        {
            using var response = await client.GetAsync(Route + action);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        Assert.Equal(0, procedures.YearCalls);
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
        new SadContext(new DbContextOptionsBuilder<SadContext>().UseInMemoryDatabase("department-publications").Options))
    {
        public int YearCalls { get; private set; }
        public (string?, string?)? Received { get; private set; }

        public override Task<List<SpRecAccreditationYearResult>?> SpRec_AcreditacionAñosAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            YearCalls++;
            return Task.FromResult<List<SpRecAccreditationYearResult>?>([new() { Año = "2024" }, new() { Año = "2022" }]);
        }

        public override Task<List<SpRecDepartmentPublicationsResult>?> SpRec_PublicacionesxDepartamentoXPicAsync(
            string? desde, string? hasta, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Received = (desde, hasta);
            return Task.FromResult<List<SpRecDepartmentPublicationsResult>?>([
                new() { Año = "2022 ", PRJ_ISI_DA = 3, PRJ_ISI_DCS = 4, PRJ_ISI_DE = 6, PRJ_OIC_FEN = 5 },
                new() { Año = "2024 ", PRJ_ISI_DA = 4, PRJ_OIC_FEN = 8 },
            ]);
        }
    }
}
