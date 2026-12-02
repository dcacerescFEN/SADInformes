using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Application.Common.Interfaces;
using Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommittee;
using Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommitteeObservation;
using Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommittee;
using Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommitteeEntry;
using Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommitteeFilters;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Domain.Entities.Sad.Tables.dbo;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace WebApi.Tests;

public sealed class PermanenceCommitteeTests
{
    private const string FiltersRoute = "/api/reports/regulation/permanence-committee/filters";
    private const string ReportRoute = "/api/reports/regulation/permanence-committee/report";
    private const string SaveRoute = "/api/reports/regulation/permanence-committee/save";
    private const string ObservationRoute =
        "/api/reports/regulation/permanence-committee/observation";
    private const string ExportRoute = "/api/reports/regulation/permanence-committee/export";
    private const string Access = "PERMISSION_REPORT_ACCESS_REPORT_MODULE";
    private const string View = "PERMISSION_REPORT_VIEW_REGULATION";
    private const string Edit = "PERMISSION_REPORT_EDIT_PERMANENCE_COMMITTEE";

    [Fact]
    public async Task Filters_list_the_causal_periods_the_entry_years_and_the_legacy_careers()
    {
        var procedures = new Procedures();
        var response = await new GetPermanenceCommitteeFiltersHandler(
                procedures, new ApiResponseService())
            .Handle(new GetPermanenceCommitteeFilters(" 20252 ", "ic"), default);

        Assert.Equal(1, procedures.CausalPeriodCalls);
        Assert.Equal(0, procedures.AcademicPeriodCalls);
        // The entry years follow the causal period and the career of the request.
        Assert.Equal(("20252", "IC"), procedures.ReceivedYearFilters);
        // The causal periods are all real periods: the frontend selects the first one.
        Assert.Equal(
            new[] { ("20252", "2025 Segundo Semestre"), ("20251", "20251") },
            response.Data.Periods.Select(option => (option.Value, option.Text)).ToArray());
        Assert.Equal(
            new[] { ("", "Todos"), ("2021", "2021"), ("2020", "2020") },
            response.Data.Years.Select(option => (option.Value, option.Text)).ToArray());
        Assert.Equal(
            new[]
            {
                ("", "Todas"),
                ("IC", "Ingenieria Comercial"),
                ("IICG", "Ingenieria en Informacion y Control de Gestion"),
                ("CA", "Contador Auditor"),
            },
            response.Data.Careers.Select(option => (option.Value, option.Text)).ToArray());
    }

    [Fact]
    public async Task Filters_fall_back_to_the_legacy_academic_periods()
    {
        var procedures = new Procedures { NoCausalPeriods = true };
        var response = await new GetPermanenceCommitteeFiltersHandler(
                procedures, new ApiResponseService())
            .Handle(new GetPermanenceCommitteeFilters(null, null), default);

        Assert.Equal(("20260", 0, "NO", "SEMESTRAL"), procedures.ReceivedAcademicPeriods);
        // The legacy fallback labelled each period with its own code and never
        // added a synthetic empty period.
        Assert.Equal(
            new[] { ("20261", "20261") },
            response.Data.Periods.Select(option => (option.Value, option.Text)).ToArray());
        Assert.Equal(("", ""), procedures.ReceivedYearFilters);
    }

    [Theory]
    [InlineData("12345678901", "IC", "El período no es válido.")]
    [InlineData("20252", "OTRO", "La carrera no es válida.")]
    [InlineData(null, "MCA", "La carrera no es válida.")]
    public async Task Filters_reject_invalid_filters_without_calling_the_procedures(
        string? period, string? career, string message)
    {
        var procedures = new Procedures();
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            new GetPermanenceCommitteeFiltersHandler(procedures, new ApiResponseService())
                .Handle(new GetPermanenceCommitteeFilters(period, career), default));

        Assert.Equal(message, error.Message);
        Assert.Equal(0, procedures.CausalPeriodCalls);
    }

    [Fact]
    public async Task Report_maps_every_selected_column_and_passes_the_three_filters()
    {
        var procedures = new Procedures();
        var response = await new GetPermanenceCommitteeHandler(
                procedures, procedures.Database, new ApiResponseService())
            .Handle(new GetPermanenceCommittee(" 20252 ", " 2020 ", "ic"), default);

        Assert.Equal(("20252", "2020", "IC"), procedures.ReceivedReportFilters);
        Assert.Equal(("20252", "2020", "IC"),
            (response.Data.Period, response.Data.EntryYear, response.Data.Career));
        Assert.Collection(
            response.Data.Rows,
            row => Assert.Equal(
                ("A1", "S1", "20252", "PEREZ SOTO ANA", "2020", "Ingenieria Comercial",
                    120, 7, 5m, 3m, "APROBADA", "Comité I", "Se aprueba", "", "24-07-2026"),
                (row.StudentCode, row.RequestCode, row.CausalPeriod, row.Name,
                    row.EntryYear, row.Career, row.ApprovedCredits, row.FailedCredits,
                    row.WeightedAverage, row.RelativePosition, row.Resolution,
                    row.Authority, row.Observation, row.ObservationAudit, row.CommitteeDate)),
            row => Assert.Equal(
                ("A2", "", "20252", "DIAZ BETO", "", "", 0, 0, 0m, 0m, "", "", "", "", ""),
                (row.StudentCode, row.RequestCode, row.CausalPeriod, row.Name,
                    row.EntryYear, row.Career, row.ApprovedCredits, row.FailedCredits,
                    row.WeightedAverage, row.RelativePosition, row.Resolution,
                    row.Authority, row.Observation, row.ObservationAudit, row.CommitteeDate)));
    }

    [Fact]
    public async Task Entry_returns_the_latest_resolution_and_observation_without_the_report()
    {
        var procedures = new Procedures();
        procedures.Database.ComitePermanenciaResoluciones.AddRange(
            new ComitePermanenciaResolucion
            {
                IdResolucion = 1, CodSolicitud = "S1", CodAlumno = "A1", PeriodoCausal = "20252",
                FechaComite = new DateTime(2026, 8, 12), Resolucion = "APROBADA",
                Autoridad = "Comité I", FechaGraba = new DateTime(2026, 8, 12, 9, 0, 0),
            },
            new ComitePermanenciaResolucion
            {
                IdResolucion = 2, CodSolicitud = "S1", CodAlumno = "A1", PeriodoCausal = "20252",
                FechaComite = new DateTime(2026, 8, 13), Resolucion = "DENEGADA",
                Autoridad = "Comité III", FechaGraba = new DateTime(2026, 8, 13, 10, 0, 0),
            });
        procedures.Database.ComitePermanenciaObservaciones.AddRange(
            Observation(1, "S1", "A1", "20252", "Primera", "usuario-a",
                new DateTime(2026, 8, 12, 9, 0, 0)),
            Observation(2, "S1", "A1", "20252", "Última", "usuario-b",
                new DateTime(2026, 8, 13, 10, 0, 0)));
        await procedures.Database.SaveChangesAsync();

        var response = await new GetPermanenceCommitteeEntryHandler(
                procedures.Database, new ApiResponseService())
            .Handle(new GetPermanenceCommitteeEntry(" A1 ", "S1", " 20252 ", "ANA"), default);

        Assert.Equal(("A1", "S1", "20252", "ANA", "DENEGADA", "Comité III", "2026-08-13",
            "Última", true),
            (response.Data.StudentCode, response.Data.RequestCode, response.Data.CausalPeriod,
                response.Data.Name, response.Data.Resolution, response.Data.Authority,
                response.Data.CommitteeDate, response.Data.Observation, response.Data.Confirmed));
        Assert.Equal(0, procedures.ReportCalls);
    }

    [Fact]
    public async Task Report_accepts_the_legacy_empty_filters()
    {
        var procedures = new Procedures();
        var response = await new GetPermanenceCommitteeHandler(
                procedures, procedures.Database, new ApiResponseService())
            .Handle(new GetPermanenceCommittee(null, " ", ""), default);

        Assert.Equal(("", "", ""), procedures.ReceivedReportFilters);
        Assert.Equal(("", "", ""),
            (response.Data.Period, response.Data.EntryYear, response.Data.Career));
        Assert.Equal(2, response.Data.Rows.Count);
    }

    [Theory]
    [InlineData("12345678901", "2020", "IC", "El período no es válido.")]
    [InlineData("20252", "20200", "IC", "El año de ingreso no es válido.")]
    [InlineData("20252", "20a0", "IC", "El año de ingreso no es válido.")]
    [InlineData("20252", "2020", "MCA", "La carrera no es válida.")]
    public async Task Report_rejects_invalid_filters_without_calling_the_procedure(
        string? period, string? entryYear, string? career, string message)
    {
        var procedures = new Procedures();
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            new GetPermanenceCommitteeHandler(procedures, procedures.Database, new ApiResponseService())
                .Handle(new GetPermanenceCommittee(period, entryYear, career), default));

        Assert.Equal(message, error.Message);
        Assert.Equal(0, procedures.ReportCalls);
    }

    [Fact]
    public async Task Save_writes_the_resolution_and_the_observation_of_each_item()
    {
        var procedures = new Procedures();
        procedures.ObservationResults.Enqueue(1);
        procedures.ObservationResults.Enqueue(1);
        var response = await new SavePermanenceCommitteeHandler(
                procedures, new ApiResponseService())
            .Handle(new SavePermanenceCommittee(new(
            [
                new(" S1 ", " A1 ", " 20252 ", "2026-08-13", " aprobada ", "Comité I", " Se aprueba "),
                new(null, "A2", "20252", "2026-08-13", "DENEGADA", "Comité III", ""),
            ]), "usuario-audit"), default);

        Assert.Equal(
            new[]
            {
                new ResolutionWrite("S1", "A1", "20252", new DateTime(2026, 8, 13),
                    "APROBADA", "Comité I", "usuario-audit"),
                new ResolutionWrite(null, "A2", "20252", new DateTime(2026, 8, 13),
                    "DENEGADA", "Comité III", "usuario-audit"),
            },
            procedures.ResolutionWrites.ToArray());
        Assert.Equal(
            new[]
            {
                new ObservationWrite("S1", "A1", "20252", "Se aprueba", "usuario-audit"),
                new ObservationWrite(null, "A2", "20252", "", "usuario-audit"),
            },
            procedures.ObservationWrites.ToArray());
        Assert.Equal((2, 2, 0, 0),
            (response.Data.Saved, response.Data.Observations,
                response.Data.Duplicates, response.Data.EmptyObservations));
        Assert.Empty(response.Data.Errors);
        Assert.Contains("Se guardaron 2 evaluaciones de comité.", response.Data.Message);
    }

    [Fact]
    public async Task Save_counts_duplicate_and_first_empty_observations()
    {
        var procedures = new Procedures();
        procedures.ObservationResults.Enqueue(0);
        procedures.ObservationResults.Enqueue(-1);
        var response = await new SavePermanenceCommitteeHandler(
                procedures, new ApiResponseService())
            .Handle(new SavePermanenceCommittee(new(
            [
                new("S1", "A1", "20252", "2026-08-13", "APROBADA", "Comité II", "Sin cambios"),
                new("S2", "A2", "20252", "2026-08-13", "APROBADA", "Comité II", ""),
            ]), "usuario"), default);

        Assert.Equal((2, 0, 1, 1),
            (response.Data.Saved, response.Data.Observations,
                response.Data.Duplicates, response.Data.EmptyObservations));
        Assert.Empty(response.Data.Errors);
        Assert.Contains("1 observación(es) ya estaban registradas.", response.Data.Message);
        Assert.Contains("no pueden estar vacías", response.Data.Message);
    }

    [Fact]
    public async Task Save_rejects_invalid_items_and_keeps_the_valid_ones()
    {
        var procedures = new Procedures();
        procedures.ObservationResults.Enqueue(1);
        var response = await new SavePermanenceCommitteeHandler(
                procedures, new ApiResponseService())
            .Handle(new SavePermanenceCommittee(new(
            [
                new("S1", "A1", "20252", "2026-08-13", "OTRA", "Comité I", ""),
                new("S2", "A2", "20252", "2026-08-13", "DENEGADA", "Comité I", ""),
                new("S3", "A3", "20252", "2026-08-13", "APROBADA", "Comité I", new string('x', 1001)),
                new("S4", "A4", "20252", "13/08/2026", "APROBADA", "Comité I", ""),
                new("S5", " ", "20252", "2026-08-13", "APROBADA", "Comité III", ""),
                new("S6", "A6", "20252123456", "2026-08-13", "APROBADA", "Comité III", ""),
                new(new string('s', 31), "A7", "20252", "2026-08-13", "APROBADA", "Comité III", ""),
                new("S8", "A8", "20252", "2026-08-13", "APROBADA", "Comité III", "Válido"),
            ]), "usuario"), default);

        Assert.Equal((1, 1, 0, 0),
            (response.Data.Saved, response.Data.Observations,
                response.Data.Duplicates, response.Data.EmptyObservations));
        Assert.Equal(
            new[]
            {
                "El alumno A1: Debe seleccionar una resolución válida.",
                "El alumno A2: La autoridad seleccionada no es válida para la resolución.",
                "El alumno A3: La observación no puede superar los 1000 caracteres.",
                "El alumno A4: La fecha del comité no es válida.",
                "El alumno no es válido.",
                "El alumno A6: El período no es válido.",
                "El alumno A7: La solicitud no es válida.",
            },
            response.Data.Errors);
        var write = Assert.Single(procedures.ResolutionWrites);
        Assert.Equal("A8", write.StudentCode);
    }

    [Fact]
    public async Task Save_accepts_the_legacy_yyyyMMdd_date_format()
    {
        var procedures = new Procedures();
        var response = await new SavePermanenceCommitteeHandler(
                procedures, new ApiResponseService())
            .Handle(new SavePermanenceCommittee(new(
            [
                new("S1", "A1", "20252", "20260813", "APROBADA", "Comité I", ""),
            ]), "usuario"), default);

        Assert.Empty(response.Data.Errors);
        Assert.Equal(new DateTime(2026, 8, 13), Assert.Single(procedures.ResolutionWrites).CommitteeDate);
    }

    [Fact]
    public async Task Save_keeps_the_previous_items_when_a_later_write_fails()
    {
        var procedures = new Procedures { FailResolutionFor = "A2" };
        procedures.ObservationResults.Enqueue(1);
        var response = await new SavePermanenceCommitteeHandler(
                procedures, new ApiResponseService())
            .Handle(new SavePermanenceCommittee(new(
            [
                new("S1", "A1", "20252", "2026-08-13", "APROBADA", "Comité I", "Primera"),
                new("S2", "A2", "20252", "2026-08-13", "APROBADA", "Comité I", "Segunda"),
            ]), "usuario"), default);

        Assert.Equal(1, response.Data.Saved);
        Assert.Equal(1, response.Data.Observations);
        Assert.Equal(new[] { "No fue posible grabar al alumno A2." }, response.Data.Errors);
        Assert.DoesNotContain("private-sql", response.Data.Message);
    }

    [Fact]
    public async Task Save_without_items_is_rejected()
    {
        var procedures = new Procedures();
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            new SavePermanenceCommitteeHandler(procedures, new ApiResponseService())
                .Handle(new SavePermanenceCommittee(
                    new SavePermanenceCommitteeRequestDTO(null), "usuario"), default));

        Assert.Equal("Debe seleccionar al menos un alumno para grabar.", error.Message);
        Assert.Empty(procedures.ResolutionWrites);
    }

    [Fact]
    public async Task Endpoints_reject_requests_without_a_token()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(FiltersRoute)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(ReportRoute)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(ExportRoute)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync(SaveRoute, Body())).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync(ObservationRoute, ObservationBody())).StatusCode);
        Assert.Equal(0, procedures.CausalPeriodCalls);
        Assert.Empty(procedures.ResolutionWrites);
        Assert.Empty(procedures.ObservationWrites);
    }

    [Fact]
    public async Task Save_endpoint_requires_the_edit_permission()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        Assert.Equal(HttpStatusCode.Forbidden,
            (await client.PostAsJsonAsync(SaveRoute, Body())).StatusCode);
        Assert.Empty(procedures.ResolutionWrites);
    }

    [Fact]
    public async Task Read_endpoints_require_the_module_and_the_regulation_permissions()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();

        client.SetBearer(tokens.CreateToken("SADInformes", Access));
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(FiltersRoute)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(ReportRoute)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(ExportRoute)).StatusCode);

        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync(FiltersRoute)).StatusCode);
        Assert.Equal(HttpStatusCode.OK,
            (await client.GetAsync(ReportRoute + "?period=20252&entryYear=2020&career=IC")).StatusCode);
    }

    [Fact]
    public async Task Save_endpoint_uses_the_audit_user_and_the_json_items()
    {
        var procedures = new Procedures();
        procedures.ObservationResults.Enqueue(1);
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View, Edit));

        using var response = await client.PostAsJsonAsync(SaveRoute, Body());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var data = json.RootElement.GetProperty("data");
        Assert.Equal(1, data.GetProperty("saved").GetInt32());
        Assert.Equal(1, data.GetProperty("observations").GetInt32());
        Assert.Equal(0, data.GetProperty("duplicates").GetInt32());
        Assert.Equal(0, data.GetProperty("emptyObservations").GetInt32());
        var write = Assert.Single(procedures.ResolutionWrites);
        Assert.Equal(("S1", "A1", "20252", new DateTime(2026, 8, 13), "APROBADA",
                "Comité I", "usuario-prueba"),
            (write.RequestCode, write.StudentCode, write.CausalPeriod, write.CommitteeDate,
                write.Resolution, write.Authority, write.User));
    }

    [Fact]
    public async Task Export_returns_the_report_columns_as_an_xlsx_named_after_the_period()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var response = await client.GetAsync(ExportRoute + "?period=20252&career=IC");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl!.NoStore);
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("evaluacion_comite_permanencia_20252.xlsx",
            response.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal(("20252", "", "IC"), procedures.ReceivedReportFilters);

        var bytes = await response.Content.ReadAsByteArrayAsync();
        using var archive = new ZipArchive(new MemoryStream(bytes));
        using var sheet = new StreamReader(archive.GetEntry("xl/worksheets/sheet1.xml")!.Open());
        var xml = sheet.ReadToEnd();
        foreach (var header in new[]
                 {
                     "Código", "Nombre", "Carrera", "Año Ingreso", "Créditos Aprobados",
                     "Créditos Reprobados", "Promedio", "Posición", "Resolución",
                     "Autoridad", "Observación", "Fecha Comité",
                 })
            Assert.Contains(header, xml);
        Assert.Contains("PEREZ SOTO ANA", xml);
        Assert.Contains("Se aprueba", xml);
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

    [Fact]
    public async Task Endpoint_sanitizes_procedure_failures()
    {
        var procedures = new Procedures { Fail = true };
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var filters = await client.GetAsync(FiltersRoute);
        using var report = await client.GetAsync(ReportRoute);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, filters.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, report.StatusCode);
        var body = await report.Content.ReadAsStringAsync();
        Assert.Contains("El informe no está disponible.", body);
        Assert.DoesNotContain("private-sql", body);
    }

    [Theory]
    [InlineData("filters?period=12345678901", "El período no es válido.")]
    [InlineData("report?entryYear=20200", "El año de ingreso no es válido.")]
    [InlineData("report?career=OTRO", "La carrera no es válida.")]
    [InlineData("export?career=OTRO", "La carrera no es válida.")]
    public async Task Endpoint_rejects_invalid_filters_with_a_bad_request(string route, string message)
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));

        using var response = await client.GetAsync(
            "/api/reports/regulation/permanence-committee/" + route);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(message, await response.Content.ReadAsStringAsync());
        Assert.Equal(0, procedures.ReportCalls);
    }

    [Fact]
    public async Task Report_concatenates_the_observation_history_as_the_legacy_tooltip()
    {
        var procedures = new Procedures();
        procedures.Database.ComitePermanenciaObservaciones.AddRange(
            Observation(2, "S1", "A1", "20252", "Segunda observación", "usuario-b",
                new DateTime(2026, 8, 25, 9, 30, 0)),
            Observation(1, "S1", "A1", "20252", "Primera observación", "usuario-a",
                new DateTime(2026, 8, 24, 10, 0, 0)),
            Observation(3, "S1", "A1", "20251", "Otro período causal", "usuario-c",
                new DateTime(2026, 8, 23, 8, 0, 0)),
            Observation(4, "S2", "A2", "20252", "Observación de A2", "usuario-d",
                new DateTime(2026, 8, 27, 12, 0, 0)));
        await procedures.Database.SaveChangesAsync();

        var response = await new GetPermanenceCommitteeHandler(
                procedures, procedures.Database, new ApiResponseService())
            .Handle(new GetPermanenceCommittee("20252", "2020", "IC"), default);

        // Cada registro aporta fecha, usuario y observación separados por saltos de línea,
        // en orden cronológico; solo se usa el historial del período consultado.
        Assert.Equal(
            "24-08-2026 10:00\nusuario-a\nPrimera observación\n" +
            "25-08-2026 09:30\nusuario-b\nSegunda observación",
            response.Data.Rows[0].ObservationAudit);
        Assert.Equal("27-08-2026 12:00\nusuario-d\nObservación de A2",
            response.Data.Rows[1].ObservationAudit);
    }

    [Fact]
    public async Task Report_without_period_uses_the_trimmed_codes_and_skips_empty_columns()
    {
        var procedures = new Procedures();
        procedures.Database.ComitePermanenciaObservaciones.AddRange(
            Observation(6, null, " A1 ", " 20252 ", " Historial ", " usuario ",
                new DateTime(2026, 8, 26, 7, 5, 0)),
            Observation(5, null, "A1", "20252", null, "usuario-sin-observacion", null));
        await procedures.Database.SaveChangesAsync();

        var response = await new GetPermanenceCommitteeHandler(
                procedures, procedures.Database, new ApiResponseService())
            .Handle(new GetPermanenceCommittee(null, null, null), default);

        Assert.Equal(
            "usuario-sin-observacion\n26-08-2026 07:05\nusuario\nHistorial",
            response.Data.Rows[0].ObservationAudit);
        Assert.Equal("", response.Data.Rows[1].ObservationAudit);
    }

    [Fact]
    public async Task Observation_save_writes_only_the_observation_with_the_audit_user()
    {
        var procedures = new Procedures();
        procedures.ObservationResults.Enqueue(1);
        var response = await new SavePermanenceCommitteeObservationHandler(
                procedures, new ApiResponseService())
            .Handle(new SavePermanenceCommitteeObservation(
                new(" S1 ", " A1 ", " 20252 ", " Se mantiene la observación "),
                "usuario-audit"), default);

        Assert.Empty(procedures.ResolutionWrites);
        Assert.Equal(
            new[]
            {
                new ObservationWrite(
                    "S1", "A1", "20252", "Se mantiene la observación", "usuario-audit"),
            },
            procedures.ObservationWrites);
        Assert.Equal(1, response.Data.Result);
        Assert.Equal("Se guardó la observación.", response.Data.Message);
    }

    [Fact]
    public async Task Observation_save_clears_the_observation_with_an_empty_text()
    {
        var procedures = new Procedures();
        procedures.ObservationResults.Enqueue(1);
        var response = await new SavePermanenceCommitteeObservationHandler(
                procedures, new ApiResponseService())
            .Handle(new SavePermanenceCommitteeObservation(
                new("S1", "A1", "20252", "   "), "usuario"), default);

        Assert.Equal("", Assert.Single(procedures.ObservationWrites).Observation);
        Assert.Empty(procedures.ResolutionWrites);
        Assert.Equal("Se guardó la observación.", response.Data.Message);
    }

    [Theory]
    [InlineData(0, "La observación ya estaba registrada.")]
    [InlineData(-1, "La observación inicial no puede estar vacía.")]
    [InlineData(7, "No fue posible guardar la observación.")]
    public async Task Observation_save_reports_the_duplicate_and_the_first_empty_results(
        int result, string message)
    {
        var procedures = new Procedures();
        procedures.ObservationResults.Enqueue(result);
        var response = await new SavePermanenceCommitteeObservationHandler(
                procedures, new ApiResponseService())
            .Handle(new SavePermanenceCommitteeObservation(
                new("S1", "A1", "20252", "Observación"), "usuario"), default);

        Assert.Equal(result, response.Data.Result);
        Assert.Equal(message, response.Data.Message);
    }

    [Theory]
    [InlineData(" ", "20252", "El alumno no es válido.")]
    [InlineData("A1", "20252123456", "El período no es válido.")]
    public async Task Observation_save_rejects_invalid_codes_without_calling_the_procedure(
        string codAlumno, string periodoCausal, string message)
    {
        var procedures = new Procedures();
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            new SavePermanenceCommitteeObservationHandler(procedures, new ApiResponseService())
                .Handle(new SavePermanenceCommitteeObservation(
                    new("S1", codAlumno, periodoCausal, ""), "usuario"), default));

        Assert.Equal(message, error.Message);
        Assert.Empty(procedures.ObservationWrites);
    }

    [Fact]
    public async Task Observation_save_rejects_a_request_code_over_the_stored_length()
    {
        var procedures = new Procedures();
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            new SavePermanenceCommitteeObservationHandler(procedures, new ApiResponseService())
                .Handle(new SavePermanenceCommitteeObservation(
                    new("S123456789012345678901234567890", "A1", "20252", ""),
                    "usuario"), default));

        Assert.Equal("La solicitud no es válida.", error.Message);
        Assert.Empty(procedures.ObservationWrites);
    }

    [Fact]
    public async Task Observation_save_rejects_observations_over_the_legacy_limit()
    {
        var procedures = new Procedures();
        var error = await Assert.ThrowsAsync<ArgumentException>(() =>
            new SavePermanenceCommitteeObservationHandler(procedures, new ApiResponseService())
                .Handle(new SavePermanenceCommitteeObservation(
                    new("S1", "A1", "20252", new string('x', 1001)), "usuario"), default));

        Assert.Equal("La observación no puede superar los 1000 caracteres.", error.Message);
        Assert.Empty(procedures.ObservationWrites);
    }

    [Fact]
    public async Task Observation_endpoint_requires_the_edit_permission()
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();

        Assert.Equal(HttpStatusCode.Unauthorized,
            (await client.PostAsJsonAsync(ObservationRoute, ObservationBody())).StatusCode);

        client.SetBearer(tokens.CreateToken("SADInformes", Access, View));
        Assert.Equal(HttpStatusCode.Forbidden,
            (await client.PostAsJsonAsync(ObservationRoute, ObservationBody())).StatusCode);
        Assert.Empty(procedures.ObservationWrites);
        Assert.Empty(procedures.ResolutionWrites);
    }

    [Fact]
    public async Task Observation_endpoint_uses_the_audit_user_and_returns_the_result()
    {
        var procedures = new Procedures();
        procedures.ObservationResults.Enqueue(0);
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View, Edit));

        using var response = await client.PostAsJsonAsync(ObservationRoute, ObservationBody());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var data = json.RootElement.GetProperty("data");
        Assert.Equal(0, data.GetProperty("result").GetInt32());
        Assert.Equal("La observación ya estaba registrada.",
            data.GetProperty("message").GetString());
        Assert.Equal(
            new ObservationWrite("S1", "A1", "20252", "Se mantiene", "usuario-prueba"),
            Assert.Single(procedures.ObservationWrites));
        Assert.Empty(procedures.ResolutionWrites);
    }

    [Theory]
    [InlineData(" ", "20252", "El alumno no es válido.")]
    [InlineData("A1", "20251234567", "El período no es válido.")]
    public async Task Observation_endpoint_rejects_invalid_codes_with_a_bad_request(
        string codAlumno, string periodoCausal, string message)
    {
        var procedures = new Procedures();
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View, Edit));

        using var response = await client.PostAsJsonAsync(ObservationRoute, new
        {
            codSolicitud = "S1", codAlumno, periodoCausal, observacion = "Observación",
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(message, await response.Content.ReadAsStringAsync());
        Assert.Empty(procedures.ObservationWrites);
    }

    [Fact]
    public async Task Observation_endpoint_sanitizes_procedure_failures()
    {
        var procedures = new Procedures { FailObservation = true };
        var (factory, tokens) = Create(procedures);
        using var host = factory; using var signing = tokens; using var client = factory.CreateClient();
        client.SetBearer(tokens.CreateToken("SADInformes", Access, View, Edit));

        using var response = await client.PostAsJsonAsync(ObservationRoute, ObservationBody());

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("El informe no está disponible.", body);
        Assert.DoesNotContain("private-sql", body);
    }

    private static object Body() => new
    {
        items = new[]
        {
            new
            {
                codSolicitud = "S1",
                codAlumno = "A1",
                periodoCausal = "20252",
                fechaComite = "2026-08-13",
                resolucion = "APROBADA",
                autoridad = "Comité I",
                observacion = "Se aprueba",
            },
        },
    };

    private static object ObservationBody() => new
    {
        codSolicitud = "S1",
        codAlumno = "A1",
        periodoCausal = "20252",
        observacion = "Se mantiene",
    };

    private static ComitePermanenciaObservacion Observation(
        int id, string? requestCode, string studentCode, string causalPeriod,
        string? observation, string? user, DateTime? createdAt) => new()
    {
        IdObservacion = id, CodSolicitud = requestCode, CodAlumno = studentCode,
        PeriodoCausal = causalPeriod, Observacion = observation, UsuarioGraba = user,
        FechaGraba = createdAt,
    };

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
                services.AddSingleton<ISadContext>(procedures.Database);
                tokens.Configure(services); tokens.UseClient(services, "SADInformes");
            });
        });
        return (factory, tokens);
    }

    private sealed record ResolutionWrite(
        string? RequestCode, string? StudentCode, string? CausalPeriod, DateTime CommitteeDate,
        string? Resolution, string? Authority, string? User);

    private sealed record ObservationWrite(
        string? RequestCode, string? StudentCode, string? CausalPeriod, string? Observation,
        string? User);

    private sealed class Procedures : SadContextProcedures
    {
        public Procedures(SadContext? database = null)
            : base(database = database ?? NewDatabase()) => Database = database;

        /// <summary>The in-memory SAD database shared with the handlers under test.</summary>
        public SadContext Database { get; }

        private static SadContext NewDatabase()
        {
            var database = new SadContext(
                new DbContextOptionsBuilder<SadContext>()
                    .UseInMemoryDatabase("permanence-committee-" + Guid.NewGuid()).Options);
            database.AlumnosCatedras.AddRange(
                new AlumnosCatedra
                {
                    CodAlumno = "A1", Periodo = "20252", CodCatedra = "C1", CodSeccion = "01",
                    Categoria = "CURSADA", SitCatedra = "APROBADA", Ud = 120, Nota = 5m,
                },
                new AlumnosCatedra
                {
                    CodAlumno = "A1", Periodo = "20252", CodCatedra = "C2", CodSeccion = "01",
                    Categoria = "CURSADA", SitCatedra = "REPROBADA", Ud = 7, Nota = 5m,
                });
            database.SaveChanges();
            return database;
        }

        public int CausalPeriodCalls { get; private set; }
        public int AcademicPeriodCalls { get; private set; }
        public int ReportCalls { get; private set; }
        public (string? Limit, int? Modo, string? ConTodos, string? Tipo) ReceivedAcademicPeriods
            { get; private set; }
        public (string? Period, string? Career) ReceivedYearFilters { get; private set; }
        public (string? Period, string? EntryYear, string? Career) ReceivedReportFilters
            { get; private set; }
        public List<ResolutionWrite> ResolutionWrites { get; } = [];
        public List<ObservationWrite> ObservationWrites { get; } = [];
        public Queue<int> ObservationResults { get; } = new();
        public bool NoCausalPeriods { get; init; }
        public bool NoRows { get; init; }
        public bool Fail { get; init; }
        public bool FailObservation { get; init; }
        public string? FailResolutionFor { get; init; }

        public override Task<List<SpRecPeriodosCausalesComiteResult>?> SpRec_PeriodosCausalesComiteAsync(
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            CausalPeriodCalls++;
            if (Fail) throw new InvalidOperationException("private-sql");
            if (NoCausalPeriods)
                return Task.FromResult<List<SpRecPeriodosCausalesComiteResult>?>([]);
            return Task.FromResult<List<SpRecPeriodosCausalesComiteResult>?>([
                new() { Periodo = "20252", PeriodoLargo = "2025 Segundo Semestre" },
                new() { Periodo = "20251", PeriodoLargo = " " },
                new() { Periodo = " 20252 ", PeriodoLargo = "2025 Segundo Semestre" },
                new() { Periodo = " ", PeriodoLargo = "Vacío" },
            ]);
        }

        public override Task<List<SpRecPeriodosAcademicosResult>?> SpRec_PeriodosAcademicosAsync(
            string? limite, int? modo, string? conTodos, string? tipo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            AcademicPeriodCalls++;
            ReceivedAcademicPeriods = (limite, modo, conTodos, tipo);
            if (Fail) throw new InvalidOperationException("private-sql");
            return Task.FromResult<List<SpRecPeriodosAcademicosResult>?>([
                new() { Periodo = "20261", PeriodoLargo = "2026 Primer Semestre" },
            ]);
        }

        public override Task<List<SpRecAnnosIngresoCausalEliminacionComiteResult>?>
            SpRec_AnnosIngresoCausalEliminacionComiteAsync(
                string? periodo, string? carrera,
                OutputParameter<int>? returnValue = null,
                CancellationToken? cancellationToken = default)
        {
            ReceivedYearFilters = (periodo, carrera);
            if (Fail) throw new InvalidOperationException("private-sql");
            return Task.FromResult<List<SpRecAnnosIngresoCausalEliminacionComiteResult>?>([
                new() { AnioIngreso = "2021" },
                new() { AnioIngreso = " 2021 " },
                new() { AnioIngreso = "2020" },
                new() { AnioIngreso = " " },
            ]);
        }

        public override Task<List<SpRecAlumnoIndicadoresTabularResult>?>
            SpRec_AlumnoIndicadoresTabularAsync(
                string? codAlumno, OutputParameter<int>? returnValue = null,
                CancellationToken? cancellationToken = default)
        {
            return Task.FromResult<List<SpRecAlumnoIndicadoresTabularResult>?>(
                codAlumno == "A1"
                    ? [new() { Indicador = "UD", AproCur = 120, Rep = 7 },
                       new() { Indicador = "Promedio", AproCurRep = 5m }]
                    : []);
        }

        public override Task<List<SpRecEvaluacionComitePermanenciaResult>?>
            SpRec_EvaluacionComitePermanenciaAsync(
                string? periodo, string? anioIngreso, string? carrera,
                OutputParameter<int>? returnValue = null,
                CancellationToken? cancellationToken = default)
        {
            ReportCalls++;
            ReceivedReportFilters = (periodo, anioIngreso, carrera);
            if (Fail) throw new InvalidOperationException("private-sql");
            if (NoRows)
                return Task.FromResult<List<SpRecEvaluacionComitePermanenciaResult>?>([]);
            return Task.FromResult<List<SpRecEvaluacionComitePermanenciaResult>?>([
                new()
                {
                    Cod_Alumno = " A1 ", Cod_Solicitud = " S1 ", PeriodoCausal = " 20252 ",
                    Nombre = " PEREZ SOTO ANA ", AnioIngreso = " 2020 ", Tipo_Alumno = " IC ",
                    CreditosAprobados = 120, CreditosReprobados = 7,
                    PromedioPonderado = 5, PosicionRelativa = 3, FR = 1,
                    MailFen = " ana@fen.uchile.cl ", MailPersonal = " ana@correo.cl ",
                    Resolucion = " APROBADA ", Autoridad = " Comité I ",
                    PrimerNombre = " ANA ", Genero = " FEMENINO ",
                    FechaComite = " 24-07-2026 ", Observacion = " Se aprueba ",
                    FechaActualizacion = " 24-07-2026 10:00 (usuario) ",
                    FechaActualizacionOrdenar = " 202607241000 ",
                },
                new()
                {
                    Cod_Alumno = "A2", Cod_Solicitud = null, PeriodoCausal = "20252",
                    Nombre = "DIAZ BETO", AnioIngreso = null, Tipo_Alumno = null,
                    CreditosAprobados = null, CreditosReprobados = null,
                    PromedioPonderado = null, PosicionRelativa = null, FR = null,
                    Resolucion = null, Autoridad = null, FechaComite = null,
                    Observacion = null,
                },
            ]);
        }

        public override Task<int> SpIns_ComitePermanenciaResolucionAsync(
            string? codSolicitud, string? codAlumno, string? periodoCausal,
            DateTime fechaComite, string? resolucion, string? autoridad, string? usuario,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default)
        {
            if (codAlumno == FailResolutionFor)
                throw new InvalidOperationException("private-sql");
            ResolutionWrites.Add(new ResolutionWrite(
                codSolicitud, codAlumno, periodoCausal, fechaComite, resolucion, autoridad, usuario));
            return Task.FromResult(1);
        }

        public override Task<int> SpIns_ObservacionComitePermanenciaResolucionAsync(
            string? codSolicitud, string? codAlumno, string? periodoCausal, string? observacion,
            string? usuario, OutputParameter<int>? returnValue = null,
            CancellationToken? cancellationToken = default)
        {
            if (FailObservation) throw new InvalidOperationException("private-sql");
            ObservationWrites.Add(new ObservationWrite(
                codSolicitud, codAlumno, periodoCausal, observacion, usuario));
            return Task.FromResult(ObservationResults.Count > 0 ? ObservationResults.Dequeue() : 0);
        }
    }
}
