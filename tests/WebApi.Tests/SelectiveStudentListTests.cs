using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Application.Common.Interfaces;
using Application.Reports.Others.SelectiveStudentLists.Queries.GetSelectiveStudentList;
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

public sealed class SelectiveStudentListTests
{
    private const string Route = "/api/reports/others/selective-student-lists";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string Other = "PERMISSION_REPORT_VIEW_OTHER";
    private const string View = "PERMISSION_REPORT_VIEW_SELECTIVE_STUDENT_LISTS";
    private static readonly SelectiveStudentListRequestDTO Filters =
        new("IC", "REGULAR|MOTIVO", "MA", "20251", "Todos", "20252", "separado", ["EMail", "Cod_Alumno"]);

    [Fact]
    public async Task Report_splits_situation_and_name_and_returns_only_the_selected_columns_in_legacy_order()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Other, View));

        using var response = await client.PostAsJsonAsync(Route + "/report", Filters);
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl!.NoStore);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var data = json.RootElement.GetProperty("data");
        var keys = new[] { "Apellido1", "Apellido2", "Nombre1", "Nombre2", "Cod_Alumno", "EMail" };

        Assert.Equal(keys, data.GetProperty("columns").EnumerateArray().Select(column => column.GetProperty("key").GetString()));
        var row = data.GetProperty("rows").EnumerateArray().Single();
        Assert.Equal(keys, row.EnumerateObject().Select(cell => cell.Name));
        Assert.Equal("García", row.GetProperty("Apellido1").GetString());
        Assert.Equal("A1", row.GetProperty("Cod_Alumno").GetString());
        Assert.False(row.TryGetProperty("Rut", out _));
        Assert.Equal(("IC", "REGULAR", "MOTIVO", "MA", "20251", "20252", "%", "%"), procedures.Arguments);
    }

    [Fact]
    public async Task Filters_default_to_legacy_catalogues_and_change_situations_with_student_type()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Other, View));

        using var initial = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters"));
        var data = initial.RootElement.GetProperty("data");
        Assert.Equal("Todos", data.GetProperty("studentType").GetString());
        Assert.True(data.GetProperty("showsMajor").GetBoolean());
        Assert.Equal("VIGENTE", data.GetProperty("situations")[0].GetProperty("value").GetString());
        Assert.Equal("Todos", data.GetProperty("periods")[0].GetProperty("value").GetString());
        using var updated = JsonDocument.Parse(await client.GetStringAsync(Route + "/filters?studentType=IICG"));
        Assert.False(updated.RootElement.GetProperty("data").GetProperty("showsMajor").GetBoolean());
        Assert.Equal(new[] { "Todos", "IICG" }, procedures.SituationTypes);
    }

    [Theory]
    [InlineData("unknown-field")]
    [InlineData("unknown-period")]
    [InlineData("unknown-situation")]
    [InlineData("hidden-major")]
    public async Task Invalid_requests_do_not_execute_the_report(string invalid)
    {
        var request = invalid switch
        {
            "unknown-field" => Filters with { Fields = ["TipoColegio"] },
            "unknown-period" => Filters with { EntryPeriod = "19001" },
            "unknown-situation" => Filters with { Situation = "ACTIVO" },
            _ => Filters with { StudentType = "IICG" },
        };
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, Other, View));

        using var response = await client.PostAsJsonAsync(Route + "/report", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(procedures.Arguments);
    }

    [Theory]
    [InlineData(Access, Other)]
    [InlineData(Access, View)]
    [InlineData(Other, View)]
    public async Task Both_routes_require_all_three_permissions(string first, string second)
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = Create(procedures, tokens);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", first, second));

        using var filters = await client.GetAsync(Route + "/filters");
        using var report = await client.PostAsJsonAsync(Route + "/report", Filters);

        Assert.Equal(HttpStatusCode.Forbidden, filters.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, report.StatusCode);
        Assert.Empty(procedures.SituationTypes);
        Assert.Null(procedures.Arguments);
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
        new SadContext(new DbContextOptionsBuilder<SadContext>().UseInMemoryDatabase("selective-student-lists").Options))
    {
        public List<string?> SituationTypes { get; } = [];
        public (string?, string?, string?, string?, string?, string?, string?, string?)? Arguments { get; private set; }

        public override Task<List<SpRecTiposAlumnoResult>?> SpRec_TiposAlumnoAsync(
            string? incluirTodos, string? usuario, OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Assert.Equal(("SI", ""), (incluirTodos, usuario));
            return Task.FromResult<List<SpRecTiposAlumnoResult>?>([
                new() { Tipo = "Todos" }, new() { Tipo = "IC" }, new() { Tipo = "IICG" },
            ]);
        }

        public override Task<List<SpRecSituacionesAcademicasXTipoAlumnoResult>?> SpRec_SituacionesAcademicasXTipoAlumnoAsync(
            string? tipoAlumno, string? incluirTodos,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Assert.Equal("SI", incluirTodos);
            SituationTypes.Add(tipoAlumno);
            return Task.FromResult<List<SpRecSituacionesAcademicasXTipoAlumnoResult>?>([
                new() { Codigo = "VIGENTE", Descripcion = "Vigente" },
                new() { Codigo = "REGULAR|MOTIVO", Descripcion = "Regular con motivo" },
            ]);
        }

        public override Task<List<SpRecPeriodosAcademicosResult>?> SpRec_PeriodosAcademicosAsync(
            string? limite, int? modo, string? conTodos, string? tipo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Assert.Equal(("1900", 0, "SI", "%"), (limite, modo, conTodos, tipo));
            return Task.FromResult<List<SpRecPeriodosAcademicosResult>?>([
                new() { Periodo = "Todos" }, new() { Periodo = "20252" }, new() { Periodo = "20251" },
            ]);
        }

        public override Task<List<SpRecAlumnosTodoResult>?> SpRec_AlumnosTodoAsync(
            string? tipoAlumno, string? situacion, string? motivo, string? mencion,
            string? periodoIngreso, string? periodoCursado, string? periodoEgreso, string? decreto,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            Arguments = (tipoAlumno, situacion, motivo, mencion, periodoIngreso, periodoCursado, periodoEgreso, decreto);
            return Task.FromResult<List<SpRecAlumnosTodoResult>?>([
                new() { Apellido1 = "García", Nombre1 = "Ana", Cod_Alumno = "A1", Rut = "R1" },
            ]);
        }
    }
}
