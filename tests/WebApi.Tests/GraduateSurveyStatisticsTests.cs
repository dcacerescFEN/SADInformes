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

public sealed class GraduateSurveyStatisticsTests
{
    private const string Route = "/api/reports/others/graduate-survey-statistics";
    private const string Filters = "?period=20172&career=IC";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Others = "PERMISSION_REPORT_VIEW_OTHER";
    private const string Survey = "PERMISSION_REPORT_VIEW_GRADUATE_SURVEY_STATISTICS";

    [Fact]
    public async Task Filters_publish_legacy_careers_periods_and_sections_and_sample_returns_totals()
    {
        using var tokens = new TokenFactory();
        using var host = Create(new Procedures(), tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, Survey));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        var data = filters.RootElement.GetProperty("data");
        Assert.Equal(new[] { "IC", "IICG", "CA" }, data.GetProperty("careers").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal("20172", data.GetProperty("periods")[0].GetProperty("value").GetString());
        Assert.Equal(17, data.GetProperty("sections").GetArrayLength());

        using var sample = JsonDocument.Parse(await client.GetStringAsync(Route + "/sample" + Filters));
        var totals = sample.RootElement.GetProperty("data").GetProperty("totals");
        Assert.Equal(10, totals.GetProperty("sample").GetInt32());
        Assert.Equal(2, totals.GetProperty("incomplete").GetInt32());
        Assert.Equal(7, totals.GetProperty("completed").GetInt32());
    }

    [Fact]
    public async Task Assistants_returns_three_tables_with_legacy_percentages_and_averages()
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, Survey));

        using var response = await client.GetAsync(Route + "/sections/assistants" + Filters);
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl!.NoStore);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var tables = json.RootElement.GetProperty("data").GetProperty("tables");
        Assert.Equal(
            new[] { GraduateSurveyRating.TeachingAssistants, GraduateSurveyRating.EconomicsAssistants, GraduateSurveyRating.AdministrationAssistants },
            procedures.Ratings);
        Assert.Equal("Mención Economía", tables[1].GetProperty("title").GetString());
        Assert.Equal("Mención Administración", tables[2].GetProperty("title").GetString());
        Assert.Equal(new[] { "Claridad", "25,0%", "0,0%", "0,0%", "0,0%", "75,0%", "4,0" },
            tables[0].GetProperty("rows")[0].EnumerateArray().Select(cell => cell.GetString()));
    }

    [Theory]
    [InlineData("/sections/unknown?period=20172&career=IC")]
    [InlineData("/sections/assistants?period=20171&career=IC")]
    [InlineData("/sections/assistants?period=20%2717&career=IC")]
    [InlineData("/sections/assistants?period=20172&career=ALL")]
    public async Task Invalid_scope_does_not_execute_a_detail_procedure(string relativePath)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, Survey));

        using var response = await client.GetAsync(Route + relativePath);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty(procedures.Ratings);
    }

    [Theory]
    [InlineData(Access, Others)]
    [InlineData(Access, Survey)]
    [InlineData(Others, Survey)]
    public async Task Every_endpoint_requires_all_three_permissions(string first, string second)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", first, second));

        foreach (var path in new[] { "/filters", "/sample" + Filters, "/sections/assistants" + Filters })
        {
            using var response = await client.GetAsync(Route + path);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        Assert.Equal(0, procedures.PeriodCalls);
        Assert.Empty(procedures.Ratings);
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
        new SadContext(new DbContextOptionsBuilder<SadContext>().UseInMemoryDatabase("graduate-survey").Options))
    {
        public int PeriodCalls { get; private set; }
        public List<GraduateSurveyRating> Ratings { get; } = [];

        public override Task<List<SpRecGraduateSurveyPeriodResult>?> SpRec_EncuestaEgresados_PeriodosAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            PeriodCalls++;
            return Task.FromResult<List<SpRecGraduateSurveyPeriodResult>?>([new() { Periodo = "20172", PeriodoLargo = "Primavera 2017" }]);
        }

        public override Task<List<SpRecGraduateSurveySampleResult>?> SpRec_EncuestaEgresados_EstadisticasAsync(
            string? periodo, string? tipoAlumno, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Assert.Equal(("20172", "IC"), (periodo, tipoAlumno));
            return Task.FromResult<List<SpRecGraduateSurveySampleResult>?>([
                new() { Tipo = "Pregrado", Muestra = 7, EnProceso = 2, Contestadas = 4 },
                new() { Tipo = "Otros", Muestra = 3, Contestadas = 3 },
            ]);
        }

        public override Task<List<SpRecGraduateSurveyRatingResult>?> ReadGraduateSurveyRatingsAsync(
            GraduateSurveyRating rating, string? periodo, string? tipoAlumno,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Assert.Equal(("20172", "IC"), (periodo, tipoAlumno));
            Ratings.Add(rating);
            return Task.FromResult<List<SpRecGraduateSurveyRatingResult>?>([
                new() { Pregunta = "Claridad", Alternativa1 = 1, Alternativa5 = 3, Promedio = 4, Total = 4 },
            ]);
        }
    }
}
