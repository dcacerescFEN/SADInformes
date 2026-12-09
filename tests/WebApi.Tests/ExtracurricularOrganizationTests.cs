using System.Net;
using System.Text.Json;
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

public sealed class ExtracurricularOrganizationTests
{
    private const string Route = "/api/reports/others/extracurricular-organizations";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Others = "PERMISSION_REPORT_VIEW_OTHER";
    private const string View = "PERMISSION_REPORT_VIEW_EXTRACURRICULAR_ORGANIZATIONS";

    [Fact]
    public async Task Filters_and_report_use_the_legacy_procedures_and_project_type()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));

        using var initial = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        Assert.Equal(new[] { "TODOS", "Proyecto A", "Proyecto B" }, Values(initial, "organizations"));
        Assert.Equal(new[] { "TODOS" }, Values(initial, "periods"));
        using var scoped = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters?organization=Proyecto%20A"));
        Assert.Equal(new[] { "TODOS", "20262", "20261" }, Values(scoped, "periods"));

        using var response = await client.GetAsync(Route + "/report?organization=Proyecto%20A&period=20262");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl!.NoStore);
        using var report = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var row = report.RootElement.GetProperty("data").GetProperty("rows")[0];
        Assert.Equal("001", row.GetProperty("studentCode").GetString());
        Assert.EndsWith("/P-1.jpg", row.GetProperty("photoUrl").GetString());
        Assert.Equal(5.625m, row.GetProperty("previousAverage").GetDecimal());
        Assert.Equal(("20262", "Proyecto A", "PROYECTO EXTRACURRICULAR"), procedures.ReportArguments);
        Assert.Equal("PROYECTO EXTRACURRICULAR", procedures.OrganizationType);

        using var all = await client.GetAsync(Route + "/report?organization=TODOS&period=Todos");
        all.EnsureSuccessStatusCode();
        Assert.Equal(("TODOS", "TODOS", "PROYECTO EXTRACURRICULAR"), procedures.ReportArguments);
    }

    [Theory]
    [InlineData("organization=Proyecto%20A&period=20252")]
    [InlineData("organization=Proyecto%20C&period=TODOS")]
    [InlineData("organization=TODOS&period=20262")]
    [InlineData("organization=Proyecto%20A")]
    public async Task Rejects_inconsistent_filters_before_reading_participants(string query)
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));

        using var response = await client.GetAsync(Route + "/report?" + query);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(procedures.ReportArguments);
    }

    [Theory]
    [InlineData(Access, Others)]
    [InlineData(Access, View)]
    [InlineData(Others, View)]
    public async Task Both_endpoints_require_all_three_permissions(string first, string second)
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", first, second));

        using var filters = await client.GetAsync(Route + "/filters");
        using var report = await client.GetAsync(Route + "/report?organization=TODOS&period=TODOS");
        Assert.Equal(HttpStatusCode.Forbidden, filters.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, report.StatusCode);
        Assert.Null(procedures.OrganizationType);
        Assert.Null(procedures.ReportArguments);
    }

    private static IEnumerable<string?> Values(JsonDocument doc, string field) =>
        doc.RootElement.GetProperty("data").GetProperty(field).EnumerateArray()
            .Select(option => option.GetProperty("value").GetString());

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

    private sealed class Procedures() : SadContextProcedures(new SadContext(new DbContextOptionsBuilder<SadContext>().Options))
    {
        public string? OrganizationType { get; private set; }
        public (string? Period, string? Organization, string? Type)? ReportArguments { get; private set; }

        public override Task<List<SpRecOrganismosResult>> SpRec_OrganismosAsync(
            string? tipo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            OrganizationType = tipo;
            return Task.FromResult<List<SpRecOrganismosResult>>([
                new() { Organismo = "Proyecto A" }, new() { Organismo = "Proyecto B" },
            ]);
        }

        public override Task<List<SpRecOrganismoPeriodosResult>> SpRec_OrganismoPeriodosAsync(
            string? organismo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecOrganismoPeriodosResult>>(organismo == "Proyecto A"
                ? [new() { Periodo = "20262" }, new() { Periodo = "20261" }, new()] : []);

        public override Task<List<SpRecOrganismosParticipantesResult>> SpRec_OrganismosParticipantesAsync(
            string? periodo, string? organismo, string? tipo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            ReportArguments = (periodo, organismo, tipo);
            return Task.FromResult<List<SpRecOrganismosParticipantesResult>>([
                new() { Cod_Alumno = "001", Cod_Persona = "P-1", Carrera = "IC", PromedioPeriodoAnterior = 5.625m },
            ]);
        }
    }
}
