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

public sealed class AuthorPublicationsTests
{
    private const string Route = "/api/reports/accreditation/author-publications";
    private const string Range = "?from=2022&to=2024";
    private const string Module = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Accreditation = "PERMISSION_REPORT_VIEW_ACCREDITATION";

    [Fact]
    public async Task Returns_legacy_counts_and_weighted_categories_and_exports_numeric_values()
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Module, Accreditation));

        using var json = JsonDocument.Parse(await client.GetStringAsync(Route + "/report" + Range));
        var report = json.RootElement.GetProperty("data");
        var headers = report.GetProperty("metrics").EnumerateArray().Select(value => value.GetString()).ToArray();
        Assert.Equal(18, headers.Length);
        Assert.Equal(new[] { "Prj", "OCI", "Total" }, headers.Take(3));
        var chapter = Array.IndexOf(headers, "Capítulo de Libro");
        var author = report.GetProperty("rows")[0];
        Assert.Equal("A_01", author.GetProperty("personCode").GetString());
        var values = author.GetProperty("values");
        Assert.Equal((3L, 1.5m), Read(values[0]));
        Assert.Equal((3L, 1.25m), Read(values[1]));
        Assert.Equal((6L, 2.75m), Read(values[2]));
        Assert.Equal((2L, .75m), Read(values[chapter]));
        Assert.Equal((8L, 3.75m), Read(report.GetProperty("totals")[2]));
        Assert.Equal(("2022", "2024", "%"), procedures.Received);

        using var export = await client.GetAsync(Route + "/export" + Range);
        export.EnsureSuccessStatusCode();
        Assert.True(export.Headers.CacheControl!.NoStore);
        using var archive = new ZipArchive(await export.Content.ReadAsStreamAsync());
        using var sheet = archive.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        var rows = XDocument.Load(sheet).Descendants(ns + "row").ToArray();
        var body = rows[1].Elements(ns + "c").ToArray();
        Assert.Equal("inlineStr", body[0].Attribute("t")?.Value);
        Assert.Equal(1.5m, (decimal)body[2].Element(ns + "v")!);
        Assert.Equal(.75m, (decimal)body[2 * chapter + 2].Element(ns + "v")!);
        Assert.Equal("Docentes: 2", rows[^1].Elements(ns + "c").First().Value);
    }

    [Theory]
    [InlineData(Module)]
    [InlineData(Accreditation)]
    public async Task Routes_require_both_accreditation_and_the_report_module(string permission)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", permission));

        foreach (var endpoint in new[] { "/filters", "/report" + Range, "/export" + Range })
        {
            using var response = await client.GetAsync(Route + endpoint);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }
        Assert.Null(procedures.Received);
    }

    private static (long Count, decimal Weighted) Read(JsonElement metric) =>
        (metric.GetProperty("count").GetInt64(), metric.GetProperty("weighted").GetDecimal());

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
        new SadContext(new DbContextOptionsBuilder<SadContext>().UseInMemoryDatabase("author-publications").Options))
    {
        public (string?, string?, string?)? Received { get; private set; }

        public override Task<List<SpRecAccreditationYearResult>?> SpRec_AcreditacionAñosAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecAccreditationYearResult>?>([new() { Año = "2024" }, new() { Año = "2022" }]);

        public override Task<List<SpRecAuthorPublicationsResult>?> SpRec_AcreditacionResumenPublicacionesXAutorAsync(
            string? desde, string? hasta, string? area,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Received = (desde, hasta, area);
            return Task.FromResult<List<SpRecAuthorPublicationsResult>?>([
                new() { Nombre = "Autora 1", PersonCode = "A_01 ", PrjIsi = 3, PrjIsiWeighted = 1.5m,
                    BookChapter = 2, BookChapterWeighted = .75m, NoData = 1, NoDataWeighted = .50m,
                    Others = 5, OthersWeighted = 2m },
                new() { Nombre = "Autor 2", PersonCode = "A_02", Book = 2, BookWeighted = 1m },
            ]);
        }
    }
}
