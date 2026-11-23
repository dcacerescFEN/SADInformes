using System.Net;
using System.Text.Json;
using Application.Common.Interfaces;
using Application.Reports.Regulation.CausalAudit.Queries.GetCausalAudit;
using Application.Reports.Regulation.CausalAudit.Queries.GetCausalAuditFilters;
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

public sealed class CausalAuditTests
{
    private const string FiltersRoute =
        "/api/reports/regulation/causal-elimination-audit/filters";
    private const string ReportRoute =
        "/api/reports/regulation/causal-elimination-audit/report";
    private const string ExportRoute =
        "/api/reports/regulation/causal-elimination-audit/export";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string View = "PERMISSION_REPORT_VIEW_REGULATION";

    [Fact]
    public async Task Filters_list_the_causal_periods_and_the_legacy_careers_and_states()
    {
        var procedures = new Procedures();
        var response = await new GetCausalAuditFiltersHandler(procedures, new ApiResponseService())
            .Handle(new GetCausalAuditFilters(), default);

        Assert.Equal(1, procedures.CausalPeriodCalls);
        Assert.Equal(0, procedures.AcademicPeriodCalls);
        Assert.Equal(
            new[] { ("", "Todos"), ("20242", "2024 Segundo Semestre"), ("20231", "20231") },
            response.Data.Periods.Select(option => (option.Value, option.Text)).ToArray());
        Assert.Equal(
            new[]
            {
                ("", "Todas"),
                ("IC", "Ingenieria Comercial"),
                ("IICG", "Ingenieria en Informacion y Control de Gestion"),
                ("CA", "Contador Auditor"),
            },
            response.Data.Careers.Select(option => (option.Value, option.Text)).ToArray());
        Assert.Equal(
            new[]
            {
                ("", "Todos"),
                ("COINCIDE", "Coincide"),
                ("SOLO_SITUACION", "Solo situacion academica"),
                ("SOLO_CAUSAL", "Solo causal confirmada"),
            },
            response.Data.States.Select(option => (option.Value, option.Text)).ToArray());
    }

    [Fact]
    public async Task Filters_fall_back_to_the_academic_periods_of_the_legacy_call()
    {
        var procedures = new Procedures { NoCausalPeriods = true };
        var response = await new GetCausalAuditFiltersHandler(procedures, new ApiResponseService())
            .Handle(new GetCausalAuditFilters(), default);

        Assert.Equal(("00000", 0, "NO", "%"),
            (procedures.ReceivedLimit, procedures.ReceivedModo, procedures.ReceivedConTodos,
                procedures.ReceivedTipo));
        // The legacy fallback used the period code as the label.
        Assert.Equal(new[] { ("", "Todos"), ("20251", "20251") },
            response.Data.Periods.Select(option => (option.Value, option.Text)).ToArray());
    }

    [Fact]
    public async Task Report_maps_every_legacy_column_and_passes_the_three_filters()
    {
        var procedures = new Procedures();
        var response = await new GetCausalAuditHandler(procedures, new ApiResponseService())
            .Handle(new GetCausalAudit(" 20242 ", "ic", "solo_causal"), default);

        Assert.Equal(("20242", "IC", "SOLO_CAUSAL"), procedures.ReceivedFilters);
        Assert.Equal(("20242", "IC", "SOLO_CAUSAL"),
            (response.Data.Period, response.Data.Career, response.Data.State));
        Assert.Collection(
            response.Data.Rows,
            row => Assert.Equal(
                ("A1", "PEREZ SOTO ANA", "Ingenieria Comercial", "EN CAUSAL DE ELIMINACION",
                    "20242", "COINCIDE", "usuario", "24/07/2026"),
                (row.StudentCode, row.Name, row.Career, row.AcademicSituation, row.CausalPeriod,
                    row.AuditStatus, row.ConfirmedBy, row.ConfirmedAt)),
            row => Assert.Equal(
                ("A2", "DIAZ BETO", "", "", "", "SOLO_CAUSAL", "", ""),
                (row.StudentCode, row.Name, row.Career, row.AcademicSituation, row.CausalPeriod,
                    row.AuditStatus, row.ConfirmedBy, row.ConfirmedAt)));
    }

    [Fact]
    public async Task Empty_filters_ask_the_procedure_for_every_row()
    {
        var procedures = new Procedures();
        var response = await new GetCausalAuditHandler(procedures, new ApiResponseService())
            .Handle(new GetCausalAudit(null, null, " "), default);

        Assert.Equal(("", "", ""), procedures.ReceivedFilters);
        Assert.Equal(("", "", ""), (response.Data.Period, response.Data.Career, response.Data.State));
        Assert.Equal(1, procedures.Calls);
    }

    [Theory]
    [InlineData("12345678901", "IC", "COINCIDE", "El período no es válido.")]
    [InlineData(null, "OTRO", "COINCIDE", "La carrera no es válida.")]
    [InlineData("20242", "MCA", "COINCIDE", "La carrera no es válida.")]
    [InlineData("20242", "IC", "OTRO", "El estado de auditoría no es válido.")]
    [InlineData("20242", "IC", "TODOS", "El estado de auditoría no es válido.")]
    public async Task Invalid_filters_are_rejected_without_calling_the_procedure(
        string? period, string? career, string? state, string message)
    {
        var procedures = new Procedures();
        var handler = new GetCausalAuditHandler(procedures, new ApiResponseService());

        var error = await Assert.ThrowsAsync<ArgumentException>(
            () => handler.Handle(new GetCausalAudit(period, career, state), default));

        Assert.Equal(message, error.Message);
        Assert.Equal(0, procedures.Calls);
    }

    [Fact]
    public async Task Endpoint_rejects_requests_without_a_token()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();

        using var filters = await client.GetAsync(FiltersRoute);
        using var report = await client.GetAsync(ReportRoute);
        using var export = await client.GetAsync(ExportRoute);

        Assert.Equal(HttpStatusCode.Unauthorized, filters.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, report.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, export.StatusCode);
        Assert.Equal(0, procedures.Calls);
    }

    [Fact]
    public async Task Endpoint_rejects_the_module_permission_without_the_regulation_permission()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access));

        using var filters = await client.GetAsync(FiltersRoute);
        using var report = await client.GetAsync(ReportRoute);
        using var export = await client.GetAsync(ExportRoute);

        Assert.Equal(HttpStatusCode.Forbidden, filters.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, report.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, export.StatusCode);
        Assert.Equal(0, procedures.Calls);
    }

    [Fact]
    public async Task Endpoint_returns_filters_and_the_report_envelope_and_is_not_cacheable()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var filters = await client.GetAsync(FiltersRoute);
        Assert.Equal(HttpStatusCode.OK, filters.StatusCode);
        Assert.True(filters.Headers.CacheControl!.NoStore);
        using var filtersJson = JsonDocument.Parse(await filters.Content.ReadAsStringAsync());
        Assert.True(filtersJson.RootElement.GetProperty("success").GetBoolean());
        var data = filtersJson.RootElement.GetProperty("data");
        Assert.Equal(new[] { "", "20242", "20231" },
            data.GetProperty("periods").EnumerateArray()
                .Select(option => option.GetProperty("value").GetString()).ToArray());
        Assert.Equal(new[] { "2024 Segundo Semestre", "20231" },
            data.GetProperty("periods").EnumerateArray().Skip(1)
                .Select(option => option.GetProperty("text").GetString()).ToArray());
        Assert.Equal(new[] { "", "IC", "IICG", "CA" },
            data.GetProperty("careers").EnumerateArray()
                .Select(option => option.GetProperty("value").GetString()).ToArray());
        Assert.Equal(new[] { "Todas", "Ingenieria Comercial",
                "Ingenieria en Informacion y Control de Gestion", "Contador Auditor" },
            data.GetProperty("careers").EnumerateArray()
                .Select(option => option.GetProperty("text").GetString()).ToArray());
        Assert.Equal(new[] { "", "COINCIDE", "SOLO_SITUACION", "SOLO_CAUSAL" },
            data.GetProperty("states").EnumerateArray()
                .Select(option => option.GetProperty("value").GetString()).ToArray());

        using var report = await client.GetAsync(ReportRoute + "?period=20242&career=IC&state=COINCIDE");
        Assert.Equal(HttpStatusCode.OK, report.StatusCode);
        Assert.True(report.Headers.CacheControl!.NoStore);
        using var json = JsonDocument.Parse(await report.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("success").GetBoolean());
        var reportData = json.RootElement.GetProperty("data");
        Assert.Equal(new[] { "20242", "IC", "COINCIDE" },
            new[] { "period", "career", "state" }
                .Select(name => reportData.GetProperty(name).GetString()));
        var row = reportData.GetProperty("rows").EnumerateArray().First();
        Assert.Equal(
            new[] { "A1", "PEREZ SOTO ANA", "Ingenieria Comercial", "EN CAUSAL DE ELIMINACION",
                "20242", "COINCIDE", "usuario", "24/07/2026" },
            new[] { "studentCode", "name", "career", "academicSituation", "causalPeriod",
                    "auditStatus", "confirmedBy", "confirmedAt" }
                .Select(name => row.GetProperty(name).GetString()));
        Assert.Equal(("20242", "IC", "COINCIDE"), procedures.ReceivedFilters);
    }

    [Theory]
    [InlineData("report?period=12345678901", "El período no es válido.")]
    [InlineData("report?career=OTRO", "La carrera no es válida.")]
    [InlineData("report?state=OTRO", "El estado de auditoría no es válido.")]
    [InlineData("export?career=OTRO", "La carrera no es válida.")]
    public async Task Endpoint_rejects_invalid_filters_with_a_bad_request(string route, string message)
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var response = await client.GetAsync(
            "/api/reports/regulation/causal-elimination-audit/" + route);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(message, await response.Content.ReadAsStringAsync());
        Assert.Equal(0, procedures.Calls);
    }

    [Fact]
    public async Task Endpoint_sanitizes_procedure_failures()
    {
        var procedures = new Procedures { Fail = true };
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var filters = await client.GetAsync(FiltersRoute);
        using var report = await client.GetAsync(ReportRoute);
        using var export = await client.GetAsync(ExportRoute);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, filters.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, report.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, export.StatusCode);
        var body = await report.Content.ReadAsStringAsync();
        Assert.Contains("El informe no está disponible.", body);
        Assert.DoesNotContain("private-sql", body);
    }

    [Fact]
    public async Task Export_returns_the_legacy_columns_as_an_xlsx_named_after_the_period()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var response = await client.GetAsync(ExportRoute + "?period=20242&career=IC");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl!.NoStore);
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("auditoria_causal_eliminacion_20242.xlsx",
            response.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal(("20242", "IC", ""), procedures.ReceivedFilters);

        var bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.NotEmpty(bytes);
        using var archive = new System.IO.Compression.ZipArchive(
            new System.IO.MemoryStream(bytes));
        using var sheet = new System.IO.StreamReader(
            archive.GetEntry("xl/worksheets/sheet1.xml")!.Open());
        var xml = sheet.ReadToEnd();
        foreach (var header in new[]
                 {
                     "Codigo Alumno", "Nombre", "Carrera", "Situacion Academica",
                     "Periodo Causal", "Estado Auditoria", "Usuario Confirma", "Fecha Confirma",
                 })
            Assert.Contains(header, xml);
        Assert.Contains("EN CAUSAL DE ELIMINACION", xml);
    }

    [Fact]
    public async Task Export_names_the_file_after_the_current_day_when_no_period_is_requested()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var response = await client.GetAsync(ExportRoute);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var fileName = response.Content.Headers.ContentDisposition?.FileName ?? "";
        Assert.Matches(
            @"auditoria_causal_eliminacion_\d{8}\.xlsx",
            fileName.Replace("\"", ""));
    }

    [Fact]
    public async Task Export_without_rows_reports_an_empty_report_with_a_bad_request()
    {
        var procedures = new Procedures { NoRows = true };
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var response = await client.GetAsync(ExportRoute);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Sin datos.", await response.Content.ReadAsStringAsync());
    }

    private static (WebApplicationFactory<Program>, TokenFactory) Create(Procedures procedures)
    {
        var tokens = new TokenFactory();
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:AppConfig"] = "" }));
            builder.ConfigureServices(services =>
            {
                services.AddSingleton<ISadContextProcedures>(procedures);
                tokens.Configure(services); tokens.UseClient(services, "SADInformes");
            });
        });
        return (factory, tokens);
    }

    private sealed class Procedures() : SadContextProcedures(
        new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase("causal-audit-" + Guid.NewGuid()).Options))
    {
        public int CausalPeriodCalls { get; private set; }
        public int AcademicPeriodCalls { get; private set; }
        public int AuditCalls { get; private set; }
        public int Calls => CausalPeriodCalls + AcademicPeriodCalls + AuditCalls;
        public string? ReceivedLimit { get; private set; }
        public int? ReceivedModo { get; private set; }
        public string? ReceivedConTodos { get; private set; }
        public string? ReceivedTipo { get; private set; }
        public (string? Period, string? Career, string? State) ReceivedFilters { get; private set; }
        public bool NoCausalPeriods { get; init; }
        public bool NoRows { get; init; }
        public bool Fail { get; init; }

        public override Task<List<SpRecPeriodosCausalesComiteResult>?> SpRec_PeriodosCausalesComiteAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            CausalPeriodCalls++;
            if (Fail) throw new InvalidOperationException("private-sql");
            if (NoCausalPeriods)
                return Task.FromResult<List<SpRecPeriodosCausalesComiteResult>?>([]);
            return Task.FromResult<List<SpRecPeriodosCausalesComiteResult>?>([
                new() { Periodo = "20242", PeriodoLargo = "2024 Segundo Semestre" },
                new() { Periodo = "20231", PeriodoLargo = " " },
                new() { Periodo = " 20242 ", PeriodoLargo = "2024 Segundo Semestre" },
                new() { Periodo = " ", PeriodoLargo = "Vacío" },
            ]);
        }

        public override Task<List<SpRecPeriodosAcademicosResult>?> SpRec_PeriodosAcademicosAsync(
            string? limite, int? modo, string? conTodos, string? tipo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            AcademicPeriodCalls++;
            ReceivedLimit = limite;
            ReceivedModo = modo;
            ReceivedConTodos = conTodos;
            ReceivedTipo = tipo;
            if (Fail) throw new InvalidOperationException("private-sql");
            return Task.FromResult<List<SpRecPeriodosAcademicosResult>?>([
                new() { Periodo = "20251", PeriodoLargo = "2025 Primer Semestre" },
            ]);
        }

        public override Task<List<SpRecAuditoriaCausalEliminacionResult>?> SpRec_AuditoriaCausalEliminacionAsync(
            string? periodo, string? carrera, string? estadoAuditoria,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            AuditCalls++;
            ReceivedFilters = (periodo, carrera, estadoAuditoria);
            if (Fail) throw new InvalidOperationException("private-sql");
            if (NoRows) return Task.FromResult<List<SpRecAuditoriaCausalEliminacionResult>?>([]);
            return Task.FromResult<List<SpRecAuditoriaCausalEliminacionResult>?>([
                new()
                {
                    Cod_Alumno = " A1 ", Nombre = " PEREZ SOTO ANA ",
                    Carrera = " Ingenieria Comercial ",
                    SituacionAcademica = " EN CAUSAL DE ELIMINACION ",
                    PeriodoCausal = " 20242 ", EstadoAuditoria = " COINCIDE ",
                    UsuarioConfirma = " usuario ", FechaConfirma = " 24/07/2026 ",
                },
                new()
                {
                    Cod_Alumno = "A2", Nombre = "DIAZ BETO", Carrera = null,
                    SituacionAcademica = null, PeriodoCausal = null,
                    EstadoAuditoria = "SOLO_CAUSAL", UsuarioConfirma = null, FechaConfirma = null,
                },
            ]);
        }
    }
}
