using System.IO.Compression;
using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using Application.Common.Interfaces;
using Domain.Common;
using Domain.Entities.DocenciaWeb.Sp;
using Domain.Entities.Sad.Tables.dbo;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class HealthFormTests
{
    private const string Route = "/api/reports/others/health-form";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Others = "PERMISSION_REPORT_VIEW_OTHER";
    private const string View = "PERMISSION_REPORT_VIEW_HEALTH_FORM";

    [Fact]
    public async Task Report_and_export_use_the_selected_legacy_filter()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));

        using var all = await client.GetAsync(Route + "/report?filter=0");
        all.EnsureSuccessStatusCode();
        using var filtered = await client.GetAsync(Route + "/report?filter=17&entryPeriod=20261");
        filtered.EnsureSuccessStatusCode();
        Assert.True(filtered.Headers.CacheControl!.NoStore);
        using var response = JsonDocument.Parse(await filtered.Content.ReadAsStringAsync());
        var row = response.RootElement.GetProperty("data").GetProperty("rows")[0];
        Assert.Equal("Falta de aire\nTaquicardia", row.GetProperty("symptoms").GetString());

        using var export = await client.GetAsync(Route + "/export?filter=17&entryPeriod=20261");
        export.EnsureSuccessStatusCode();
        Assert.True(export.Headers.CacheControl!.NoStore);
        Assert.Equal("ReporteSalud.xlsx", export.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        using var archive = new ZipArchive(await export.Content.ReadAsStreamAsync());
        using var sheet = archive.GetEntry("xl/worksheets/sheet1.xml")!.Open();
        var xml = XDocument.Load(sheet);
        XNamespace spreadsheet = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        Assert.Contains(xml.Descendants(spreadsheet + "t"), cell => cell.Value == "=texto");
        Assert.Empty(xml.Descendants(spreadsheet + "f"));
        using var periodOnly = await client.GetAsync(Route + "/report?filter=0&entryPeriod=20251");
        periodOnly.EnsureSuccessStatusCode();
        Assert.Equal(new (int?, string?)[] { (0, null), (17, "20261"), (17, "20261"), (0, "20251") }, procedures.Calls);
    }

    [Theory]
    [InlineData(Access, Others)]
    [InlineData(Access, View)]
    [InlineData(Others, View)]
    public async Task All_routes_require_all_permissions(string first, string second)
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", first, second));

        using var periods = await client.GetAsync(Route + "/periods");
        using var report = await client.GetAsync(Route + "/report?filter=1&entryPeriod=20261");
        using var export = await client.GetAsync(Route + "/export?filter=1&entryPeriod=20261");
        Assert.Equal(HttpStatusCode.Forbidden, periods.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, report.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, export.StatusCode);
        Assert.Empty(procedures.Calls);
    }

    [Fact]
    public async Task Out_of_range_filters_do_not_query_DocenciaWeb()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));

        using var report = await client.GetAsync(Route + "/report?filter=-1");
        using var export = await client.GetAsync(Route + "/export?filter=19");
        using var missingPeriod = await client.GetAsync(Route + "/report?filter=17");
        using var invalidPeriod = await client.GetAsync(Route + "/export?filter=17&entryPeriod=2026X");
        Assert.Equal(HttpStatusCode.BadRequest, report.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, export.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, missingPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalidPeriod.StatusCode);
        Assert.Empty(procedures.Calls);
    }

    [Fact]
    public async Task Periods_are_distinct_entry_semesters_in_descending_order()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var sad = new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        sad.Alumnos.AddRange(
            new Alumno { Matricula = "1", SemIngresoDecreto = "20251" },
            new Alumno { Matricula = "2", SemIngresoDecreto = "20261" },
            new Alumno { Matricula = "3", SemIngresoDecreto = "20261" },
            new Alumno { Matricula = "4", SemIngresoDecreto = "" });
        await sad.SaveChangesAsync();
        using var host = Create(procedures, tokens, sad);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));

        using var response = JsonDocument.Parse(await client.GetStringAsync(Route + "/periods"));
        Assert.Equal(new[] { "20261", "20251" }, response.RootElement.GetProperty("data").GetProperty("periods")
            .EnumerateArray().Select(option => option.GetString()));
        Assert.Empty(procedures.Calls);
    }

    private static WebApplicationFactory<Program> Create(Procedures procedures, TokenFactory tokens, SadContext? sad = null) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<IDocenciaWebProcedures>(procedures);
                if (sad is not null) services.AddSingleton<ISadContext>(sad);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });

    private sealed class Procedures : IDocenciaWebProcedures
    {
        public List<(int? Filter, string? Period)> Calls { get; } = [];

        public Task<List<SpRecFormularioSaludResult>> SpRec_FormularioSaludAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Calls.Add((0, null));
            return Task.FromResult(Rows());
        }

        public Task<List<SpRecFormularioSaludResult>> SpRec_FormularioSaludFiltrosAsync(
            int? filtro, string? periodo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Calls.Add((filtro, periodo));
            return Task.FromResult(Rows());
        }

        private static List<SpRecFormularioSaludResult> Rows() =>
            [new() { Nombre = "=texto", FaltaAire = "Falta de aire", Taquicardia = "Taquicardia" }];

        public Task<List<SpRecFECatedrasResult>?> SpRec_FE_CatedrasAsync(
            string? codPersona, string? periodo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<List<SpRecFEModulosResult>?> SpRec_FE_ModulosAsync(
            int? tipoModulo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
