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

public sealed class SportsTeamStudentTests
{
    private const string Route = "/api/reports/others/sports-team-students";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Others = "PERMISSION_REPORT_VIEW_OTHER";
    private const string View = "PERMISSION_REPORT_VIEW_SPORTS_TEAM_STUDENTS";

    [Fact]
    public async Task Preserves_the_legacy_defaults_and_hides_zero_averages()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, View));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        var data = filters.RootElement.GetProperty("data");
        Assert.Equal("20262", data.GetProperty("defaultPeriod").GetString());
        Assert.Equal("TODAS", data.GetProperty("defaultTeam").GetString());
        Assert.Equal("TODOS", data.GetProperty("periods")[0].GetProperty("value").GetString());
        Assert.Equal("Vóleibol", data.GetProperty("teams")[1].GetProperty("value").GetString());

        using var response = await client.GetAsync(Route + "/report?period=20262&team=V%C3%B3leibol");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl!.NoStore);
        Assert.Equal(("20262", "Vóleibol"), procedures.ReportArguments);
        using var report = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var row = report.RootElement.GetProperty("data").GetProperty("rows")[0];
        Assert.Equal("001", row.GetProperty("studentCode").GetString());
        Assert.EndsWith("/P-1.jpg", row.GetProperty("photoUrl").GetString());
        Assert.Equal(JsonValueKind.Null, row.GetProperty("previousAverage").ValueKind);
        Assert.Equal(5.625m, row.GetProperty("cumulativeAverage").GetDecimal());

        using var all = await client.GetAsync(Route + "/report?period=Todos&team=Todas");
        all.EnsureSuccessStatusCode();
        Assert.Equal(("TODOS", "TODAS"), procedures.ReportArguments);
    }

    [Theory]
    [InlineData("period=19001&team=TODAS")]
    [InlineData("period=20262&team=Inventado")]
    [InlineData("period=20262")]
    public async Task Rejects_invalid_filters_before_reading_the_report(string query)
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
    public async Task Requires_all_permissions_for_filters_and_report(string first, string second)
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", first, second));

        using var filters = await client.GetAsync(Route + "/filters");
        using var report = await client.GetAsync(Route + "/report?period=TODOS&team=TODAS");
        Assert.Equal(HttpStatusCode.Forbidden, filters.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, report.StatusCode);
        Assert.Equal(0, procedures.CatalogCalls);
        Assert.Null(procedures.ReportArguments);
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

    private sealed class Procedures() : SadContextProcedures(new SadContext(new DbContextOptionsBuilder<SadContext>().Options))
    {
        public int CatalogCalls { get; private set; }
        public (string? Period, string? Team)? ReportArguments { get; private set; }

        public override Task<List<SpRecOrganismosResult>> SpRec_SeleccionesDeportivasAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            CatalogCalls++;
            return Task.FromResult<List<SpRecOrganismosResult>>([new() { Organismo = "Vóleibol" }]);
        }

        public override Task<List<SpRecOrganismoPeriodosResult>> SpRec_SeleccionesDeportivasPeriodosAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            CatalogCalls++;
            return Task.FromResult<List<SpRecOrganismoPeriodosResult>>([
                new() { Periodo = "20262" }, new() { Periodo = "20261" }, new(),
            ]);
        }

        public override Task<List<SpRecSeleccionadosDeportivosResult>> SpRec_SeleccionadosDeportivosAsync(
            string? periodo, string? seleccion,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            ReportArguments = (periodo, seleccion);
            return Task.FromResult<List<SpRecSeleccionadosDeportivosResult>>([
                new()
                {
                    Cod_Alumno = "001", Cod_Persona = "P-1", Carrera = "IC", Situacion = "Regular",
                    PeriodoAnterior = "", PromedioPeriodoAnterior = 0, PromedioAcumulado = 5.625m,
                },
            ]);
        }
    }
}
