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

public sealed class GraduateSurveyTeacherTests
{
    private const string Route = "/api/reports/others/graduate-survey-teachers";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Others = "PERMISSION_REPORT_VIEW_OTHER";
    private const string Teachers = "PERMISSION_REPORT_VIEW_GRADUATE_SURVEY_TEACHERS";
    private const string ValidReport = "/report?career=IC&from=20171&to=20172";

    [Fact]
    public async Task Filters_and_empty_rankings_keep_the_legacy_periods_and_sample()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, Teachers));

        using var filters = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        var options = filters.RootElement.GetProperty("data");
        Assert.Equal(new[] { "IC", "IICG" }, Values(options, "careers"));
        Assert.Equal(new[] { "20171", "20172" }, Values(options, "periods"));

        using var response = await client.GetAsync(Route + ValidReport);
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl!.NoStore);
        using var report = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var data = report.RootElement.GetProperty("data");
        Assert.Equal(("IC", "20171", "20172"), procedures.SampleArguments);
        var totals = data.GetProperty("sample").GetProperty("totals");
        Assert.Equal(12, totals.GetProperty("sample").GetInt32());
        Assert.Equal(9, totals.GetProperty("completed").GetInt32());
        var rankings = data.GetProperty("rankings").EnumerateArray().ToArray();
        Assert.Equal(new[] { "theory", "practice", "teaching", "total" },
            rankings.Select(item => item.GetProperty("key").GetString()));
        Assert.All(rankings, ranking =>
        {
            Assert.Empty(ranking.GetProperty("columns").EnumerateArray());
            Assert.Empty(ranking.GetProperty("rows").EnumerateArray());
        });
    }

    [Theory]
    [InlineData("career=CA&from=20171&to=20172")]
    [InlineData("career=IC&from=20172&to=20171")]
    [InlineData("career=IC&from=20170&to=20172")]
    [InlineData("career=IC&from=2017%27&to=20172")]
    public async Task Invalid_scope_does_not_read_the_sample(string query)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Others, Teachers));

        using var response = await client.GetAsync(Route + "/report?" + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(procedures.SampleArguments);
    }

    [Theory]
    [InlineData(Access, Others)]
    [InlineData(Access, Teachers)]
    [InlineData(Others, Teachers)]
    public async Task Both_endpoints_require_all_three_permissions(string first, string second)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", first, second));

        using var filters = await client.GetAsync(Route + "/filters");
        using var report = await client.GetAsync(Route + ValidReport);

        Assert.Equal(HttpStatusCode.Forbidden, filters.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, report.StatusCode);
        Assert.Equal(0, procedures.PeriodCalls);
        Assert.Null(procedures.SampleArguments);
    }

    private static IEnumerable<string?> Values(JsonElement data, string field) =>
        data.GetProperty(field).EnumerateArray().Select(option => option.GetProperty("value").GetString());

    private static WebApplicationFactory<Program> Create(Procedures procedures, TokenFactory tokens) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<ISadContext>(procedures.Context);
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, "SADInformes");
            });
        });

    private sealed class Procedures(SadContext context) : SadContextProcedures(context)
    {
        public Procedures() : this(new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase("graduate-survey-teachers-" + Guid.NewGuid()).Options)) { }

        public SadContext Context { get; } = context;
        public int PeriodCalls { get; private set; }
        public (string?, string?, string?)? SampleArguments { get; private set; }

        public override Task<List<SpRecGraduateSurveyPeriodResult>?> SpRec_EncuestaEgresadosProfesoresPeriodosAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            PeriodCalls++;
            return Task.FromResult<List<SpRecGraduateSurveyPeriodResult>?>([
                new() { Periodo = "20171", PeriodoLargo = "Otoño 2017" },
                new() { Periodo = "20172", PeriodoLargo = "Primavera 2017" },
            ]);
        }

        public override Task<List<SpRecGraduateSurveyTeachersSampleResult>?> SpRec_EncuestaEgresadosProfesoresMuestraAsync(
            string? tipoAlumno, string? desde, string? hasta,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            SampleArguments = (tipoAlumno, desde, hasta);
            return Task.FromResult<List<SpRecGraduateSurveyTeachersSampleResult>?>([
                new() { Periodo = "20171", Muestra = 5, Contestadas = 3 },
                new() { Periodo = "20172", Muestra = 7, Contestadas = 6 },
            ]);
        }
    }
}
