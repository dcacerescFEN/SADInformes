using System.Net;
using System.Text.Json;
using Application.Common.Interfaces;
using Application.Reports.Others.PendingGrades.Queries.GetPendingGradesFilters;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class PendingGradesTests
{
    private const string Route = "/api/reports/others/pending-grades";
    private const string Module = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Other = "PERMISSION_REPORT_VIEW_OTHER";
    private const string Pending = "PERMISSION_REPORT_VIEW_PENDING_GRADES";

    [Theory]
    [InlineData("EXEC01", "exec01")]
    [InlineData("outside", "Todos")]
    public async Task Filters_choose_the_matching_user_or_first_catalogue_entry(string username, string expected)
    {
        var procedures = new Procedures();
        var handler = new GetPendingGradesFiltersHandler(procedures, new User(username), new ApiResponseService());

        var response = await handler.Handle(new GetPendingGradesFilters(), default);

        Assert.Equal(("20040", 0, "NO", "%"), procedures.PeriodArguments);
        Assert.Equal(1, procedures.ExecutiveMode);
        Assert.Equal(["20262", "20261"], response.Data.Periods.Select(option => option.Value));
        Assert.Equal(["Todos", "exec01"], response.Data.Executives.Select(option => option.Value));
        Assert.Equal(expected, response.Data.DefaultExecutive);
    }

    [Theory]
    [InlineData("Todos")]
    [InlineData("exec01")]
    public async Task Report_forwards_the_catalogue_value_and_maps_the_six_legacy_fields(string executive)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var factory = Create(procedures, tokens);
        using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Module, Other, Pending));

        using var response = await client.GetAsync(Route + "/report?period=20262&executive=" + executive);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var row = json.RootElement.GetProperty("data").GetProperty("rows").EnumerateArray().Single();

        Assert.Equal(("20262", executive), procedures.ReportArguments);
        Assert.Equal(1, procedures.ReportCalls);
        Assert.Equal(["Ana", "A01", "C01", "Curso", "01", "Docente"],
            new[] { "name", "studentCode", "courseCode", "courseName", "section", "professors" }
                .Select(field => row.GetProperty(field).GetString()));
    }

    [Theory]
    [InlineData("period=20262&executive=")]
    [InlineData("period=20262&executive=%25")]
    [InlineData("period=19990&executive=Todos")]
    [InlineData("period=202620&executive=Todos")]
    public async Task Invalid_filters_do_not_run_the_report(string query)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var factory = Create(procedures, tokens);
        using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Module, Other, Pending));

        using var response = await client.GetAsync(Route + "/report?" + query);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, procedures.ReportCalls);
    }

    [Theory]
    [InlineData(Other, Pending)]
    [InlineData(Module, Pending)]
    [InlineData(Module, Other)]
    public async Task Both_endpoints_require_all_three_permissions(string first, string second)
    {
        var procedures = new Procedures();
        using var tokens = new TokenFactory();
        using var factory = Create(procedures, tokens);
        using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", first, second));

        using var filters = await client.GetAsync(Route + "/filters");
        using var report = await client.GetAsync(Route + "/report?period=20262&executive=Todos");

        Assert.Equal(HttpStatusCode.Forbidden, filters.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, report.StatusCode);
        Assert.Null(procedures.PeriodArguments);
        Assert.Equal(0, procedures.ReportCalls);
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

    private sealed record User(string? UserName) : IAuthService
    {
        public string? AuditUserName => UserName;
    }

    private sealed class Procedures() : SadContextProcedures(
        new SadContext(new DbContextOptionsBuilder<SadContext>().UseInMemoryDatabase("pending-grades").Options))
    {
        public (string?, int?, string?, string?)? PeriodArguments { get; private set; }
        public int? ExecutiveMode { get; private set; }
        public (string?, string?)? ReportArguments { get; private set; }
        public int ReportCalls { get; private set; }

        public override Task<List<SpRecPeriodosAcademicosResult>?> SpRec_PeriodosAcademicosAsync(
            string? limite, int? modo, string? conTodos, string? tipo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            PeriodArguments = (limite, modo, conTodos, tipo);
            return Task.FromResult<List<SpRecPeriodosAcademicosResult>?>([
                new() { Periodo = "20262", PeriodoLargo = "P'2026" },
                new() { Periodo = "20261", PeriodoLargo = "O'2026" },
            ]);
        }

        public override Task<List<SpRecEjecutivosResult>?> SpRec_EjecutivosAsync(
            int? modo, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            ExecutiveMode = modo;
            return Task.FromResult<List<SpRecEjecutivosResult>?>([new() { Usuario = "Todos" }, new() { Usuario = "exec01" }]);
        }

        public override Task<List<SpRecAlumnosConNotasPendientesResult>?> SpRec_AlumnosConNotasPendientesAsync(
            string? periodo, string? ejecutivo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            ReportCalls++;
            ReportArguments = (periodo, ejecutivo);
            return Task.FromResult<List<SpRecAlumnosConNotasPendientesResult>?>([
                new() { Nombre = "Ana", Cod_Alumno = "A01", Cod_Catedra = "C01", Nom_Catedra = "Curso",
                    Cod_Seccion = "01", Profesor = "Docente" },
            ]);
        }
    }
}
