using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Application.Common.Interfaces;
using Domain.Common;
using Domain.Constants;
using Domain.Entities.Sad.Sp;
using Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class ProfessorAttendanceTests
{
    private const string Route = "/api/reports/teaching-management/professor-attendance";
    private const string ReportFilters = "?from=2024-05-08&to=2024-05-31&teacher=P123&school=3";
    private const string ClientId = "SADInformes";
    private const string Access = "PERMISSION_" + Permission.REPORT_ACCESS;
    private const string View = "PERMISSION_" + Permission.REPORT_VIEW_TEACHING_MANAGEMENT;

    [Fact]
    public async Task School_and_period_drive_catalogues_and_report_exports_the_selected_teacher()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = CreateHost(tokens, procedures);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken(ClientId, Access, View));

        var periods = await client.GetFromJsonAsync<JsonElement>(Route + "/periods?school=3");
        var period = Assert.Single(periods.GetProperty("data").EnumerateArray());
        Assert.Equal("2024A", period.GetProperty("value").GetString());
        Assert.Equal(("OTRO", "NO", 0, "NO"), procedures.PeriodArguments);

        var teachers = await client.GetFromJsonAsync<JsonElement>(Route + "/teachers?period=2024A");
        Assert.Equal((false, "2024A"), procedures.TeacherArguments);
        Assert.Equal("%", teachers.GetProperty("data")[0].GetProperty("value").GetString());
        Assert.Equal("P123", teachers.GetProperty("data")[1].GetProperty("value").GetString());

        var report = await client.GetFromJsonAsync<JsonElement>(Route + "/report" + ReportFilters);
        var row = Assert.Single(report.GetProperty("data").GetProperty("rows").EnumerateArray());
        Assert.Equal("Profesora Prueba", row.GetProperty("teacher").GetString());
        Assert.Equal(75m, row.GetProperty("attendancePercentage").GetDecimal());

        using var response = await client.GetAsync(Route + "/export" + ReportFilters);
        response.EnsureSuccessStatusCode();
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            response.Content.Headers.ContentType?.MediaType);
        using var workbook = new ZipArchive(await response.Content.ReadAsStreamAsync());
        using var sheet = new StreamReader(workbook.GetEntry("xl/worksheets/sheet1.xml")!.Open());
        Assert.Contains("P123", await sheet.ReadToEndAsync());
        Assert.Collection(procedures.ReportCalls,
            call => Assert.Equal(("08-05-2024", "31-05-2024", "P123", "3"), call),
            call => Assert.Equal(("08-05-2024", "31-05-2024", "P123", "3"), call));
    }

    [Fact]
    public async Task All_operations_require_the_teaching_management_permission()
    {
        using var tokens = new TokenFactory();
        var procedures = new Procedures();
        using var host = CreateHost(tokens, procedures);
        using var client = host.CreateClient();
        client.SetBearer(tokens.CreateToken(ClientId, Access));

        foreach (var suffix in new[] { "/periods", "/teachers?period=2024A", "/report" + ReportFilters, "/export" + ReportFilters })
        {
            using var response = await client.GetAsync(Route + suffix);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        Assert.Null(procedures.PeriodArguments);
        Assert.Null(procedures.TeacherArguments);
        Assert.Empty(procedures.ReportCalls);
    }

    private static WebApplicationFactory<Program> CreateHost(TokenFactory tokens, Procedures procedures) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services);
                tokens.UseClient(services, ClientId);
            });
        });

    private sealed class Procedures() : SadContextProcedures(new SadContext(new DbContextOptions<SadContext>()))
    {
        public (string? Type, string? Extraordinary, int? All, string? IncludeOption)? PeriodArguments { get; private set; }
        public (bool? IncludeOption, string? Period)? TeacherArguments { get; private set; }
        public List<(string? From, string? To, string? Teacher, string? School)> ReportCalls { get; } = [];

        public override Task<List<SpRecPeriodosAcademicosIntegralResult>?> SpRec_PeriodosAcademicosIntegralAsync(
            string? limite, string? tipo, string? periodoExtraordinario, int? incluirTodosLosPeriodos, string? conTodos,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            PeriodArguments = (tipo, periodoExtraordinario, incluirTodosLosPeriodos, conTodos);
            return Task.FromResult<List<SpRecPeriodosAcademicosIntegralResult>?>(
                [new() { Periodo = "2024A", PeriodoLargo = "2024 Primer período" }]);
        }

        public override Task<List<SpRecDocentesResult>?> SpRec_DocentesAsync(
            bool? conSeleccionar, string? periodo, OutputParameter<int>? returnValue = null,
            CancellationToken? cancellationToken = default)
        {
            TeacherArguments = (conSeleccionar, periodo);
            return Task.FromResult<List<SpRecDocentesResult>?>(
                [new() { Cod_Persona = "P123", Nombre = "Profesora Prueba" }]);
        }

        public override Task<List<SpRecAsistenciaProfesorResult>?> SpRec_AsistenciaProfesorAsync(
            string? desde, string? hasta, string? profesor, string? escuela, OutputParameter<int>? returnValue = null,
            CancellationToken? cancellationToken = default)
        {
            ReportCalls.Add((desde, hasta, profesor, escuela));
            return Task.FromResult<List<SpRecAsistenciaProfesorResult>?>(
            [
                new()
                {
                    Fecha = "08-05-2024 00:00 - 31-05-2024 23:59",
                    Cod_Profesor = "P123", NombreProfesor = "Profesora Prueba", Catedra = "MBA101/01 Finanzas",
                    ClasesProgramadas = 4, Asistencia = 3, PorcentajeAsistencia = 75m, Escuela = "POSTGRADO EXECUTIVE",
                },
            ]);
        }
    }
}
