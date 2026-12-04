using Application.Common.Interfaces;
using Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationFilters;
using Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationStatus;
using Application.Reports.Ceremony.RegistrationSummary.Queries.GetCeremonyRegistrationSummary;
using Application.Reports.Ceremony.LicenseFiles.Queries.GetLicenseFiles;
using Application.Reports.Ceremony.TitleFiles.Queries.GetTitleFiles;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace WebApi.Tests;

public sealed class CeremonyRegistrationStatusTests
{
    [Fact]
    public async Task Filters_expose_periods_careers_and_states()
    {
        var procedures = new Procedures();
        var response = await new GetCeremonyRegistrationFiltersHandler(
                procedures, new ApiResponseService())
            .Handle(new GetCeremonyRegistrationFilters(), default);

        Assert.Equal(("2024", "2024 Primer Semestre"), (response.Data.Periods[0].Value,
            response.Data.Periods[0].Text));
        Assert.Equal(["IC|MA", "IC|ME", "IICG|NA", "CA|NA"],
            response.Data.Careers.Select(item => item.Value));
        Assert.Contains("SIN RESPUESTA", response.Data.States);
    }

    [Fact]
    public async Task Report_filters_IC_mention_deduplicates_and_derives_sin_respuesta()
    {
        var response = await new GetCeremonyRegistrationStatusHandler(
                new Procedures(), new ApiResponseService())
            .Handle(new GetCeremonyRegistrationStatus("2024", "IC|MA,IICG|NA", "TODOS"), default);

        Assert.Equal(2, response.Data.Rows.Count);
        Assert.Equal("MA", response.Data.Rows[0].Mention);
        Assert.Equal("NA", response.Data.Rows[1].Mention);
        Assert.Equal("SIN RESPUESTA", response.Data.Rows[0].State);
        Assert.Equal(1, response.Data.Counts["SIN RESPUESTA"]);
        Assert.Equal(1, response.Data.Counts["CONFIRMADO"]);
    }

    [Fact]
    public async Task Report_applies_the_state_filter_after_deriving_the_view_state()
    {
        var response = await new GetCeremonyRegistrationStatusHandler(
                new Procedures(), new ApiResponseService())
            .Handle(new GetCeremonyRegistrationStatus("2024", "IC|ME", "CONFIRMADO"), default);

        Assert.Single(response.Data.Rows);
        Assert.Equal("CONFIRMADO", response.Data.Rows[0].State);
        Assert.Equal(1, response.Data.Counts["CONFIRMADO"]);
        Assert.Equal(0, response.Data.Counts["SIN RESPUESTA"]);
    }

    [Fact]
    public async Task Summary_groups_students_and_totals_the_period()
    {
        var response = await new GetCeremonyRegistrationSummaryHandler(
                new Procedures(), new ApiResponseService())
            .Handle(new GetCeremonyRegistrationSummary("2024"), default);

        Assert.Equal(3, response.Data.Rows.Count);
        Assert.Equal(5, response.Data.Total);
        Assert.Equal(("IC", "MA", "PENDIENTE", 2),
            (response.Data.Rows[0].Career, response.Data.Rows[0].Mention,
                response.Data.Rows[0].State, response.Data.Rows[0].Students));
    }

    [Fact]
    public async Task License_files_map_the_sp_and_dates()
    {
        var response = await new GetLicenseFilesHandler(
                new Procedures(), new ApiResponseService())
            .Handle(new GetLicenseFiles(2, "IC", "MA", "99999"), default);

        Assert.Equal(1, response.Data.Rows.Count);
        Assert.Equal(("A1", "ANA PEREZ", "01-02-2024"),
            (response.Data.Rows[0].StudentCode, response.Data.Rows[0].Name,
                response.Data.Rows[0].DetectionDate));
    }

    [Fact]
    public async Task Title_files_map_ceremony_and_title_promotion()
    {
        var response = await new GetTitleFilesHandler(
                new Procedures(), new ApiResponseService())
            .Handle(new GetTitleFiles(3, "TODAS", "TODAS", "99999"), default);

        Assert.Single(response.Data.Rows);
        Assert.Equal(("A1", "ANA PEREZ", "2024B", "2024", "CONFIRMADO"),
            (response.Data.Rows[0].StudentCode, response.Data.Rows[0].Name,
                response.Data.Rows[0].TitlePromotion, response.Data.Rows[0].CeremonyPeriod,
                response.Data.Rows[0].CeremonyState));
    }

    private sealed class Procedures : SadContextProcedures
    {
        public Procedures() : base(new SadContext(
            new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<SadContext>()
                .UseInMemoryDatabase("ceremony-" + Guid.NewGuid()).Options)) { }

        public override Task<List<SpRecPeriodosAcademicosResult>?> SpRec_PeriodosAcademicosAsync(
            string? limite, int? modo, string? conTodos, string? tipo,
            OutputParameter<int>? returnValue = null, CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecPeriodosAcademicosResult>?>(
                [new() { Periodo = "2024", PeriodoLargo = "2024 Primer Semestre" }]);

        public override Task<List<SpRecEstadosTituloResult>?>
            SpRec_EstadosTituloAsync(string? tipoCarrera, int? expediente, string? mencion,
                string? periodo, OutputParameter<int>? returnValue = null,
                CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecEstadosTituloResult>?>(
            [
                new() { Cod_Alumno = "A1", Cod_Persona = "1-9", Nombre = "ANA PEREZ",
                    Tipo_Alumno = "IC", Decreto = "D1", Cod_Mencion = "MA",
                    FechaDeteccion = new DateTime(2024, 2, 1), PromocionCursos = "2024",
                    PromocionTitulo = "2024B", Nota = "5,5", PeriodoCeremonia = "2024",
                    EstadoCeremonia = "CONFIRMADO", PeriodoExamen = "2024" },
            ]);

        public override Task<List<SpRecEstadosLicenciaturaResult>?>
            SpRec_EstadosLicenciaturaAsync(string? tipoCarrera, int? expediente, string? mencion,
                string? periodo, OutputParameter<int>? returnValue = null,
                CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecEstadosLicenciaturaResult>?>(
            [
                new() { Cod_Alumno = "A1", Cod_Persona = "1-9", Nombre = "ANA PEREZ",
                    Tipo_Alumno = "IC", Decreto = "D1", Cod_Mencion = "MA",
                    FechaDeteccion = new DateTime(2024, 2, 1), Nota = 5.5m,
                    FechaAperturaExpediente = new DateTime(2024, 3, 1) },
            ]);

        public override Task<List<SpRecCeremoniaTitulacionEstadisticasResult>?>
            SpRec_CeremoniaTitulacionEstadisticasAsync(
                string? periodo, OutputParameter<int>? returnValue = null,
                CancellationToken? cancellationToken = default) =>
            Task.FromResult<List<SpRecCeremoniaTitulacionEstadisticasResult>?>(
            [
                new() { Carrera = "IC", Mencion = "MA", Estado = "PENDIENTE", Alumnos = 2 },
                new() { Carrera = "IC", Mencion = "ME", Estado = "CONFIRMADO", Alumnos = 1 },
                new() { Carrera = "IICG", Mencion = "", Estado = "CONFIRMADO", Alumnos = 2 },
            ]);

        public override Task<List<SpRecCeremoniaTitulacionEstadoAlumnosResult>?>
            SpRec_CeremoniaTitulacionEstadoAlumnosAsync(
                string? periodo, string? tipo_Alumno, string? mencion,
                OutputParameter<int>? returnValue = null,
                CancellationToken? cancellationToken = default)
        {
            var rows = tipo_Alumno switch
            {
                "IC" => new[]
                {
                    new SpRecCeremoniaTitulacionEstadoAlumnosResult
                    {
                        Cod_Alumno = "A1", Periodo = "2024", Nombre = "ANA PEREZ", Rut = "1-9",
                        Mencion = "MA", Estado = "PENDIENTE", Fecha = "01-01-2024 10:00",
                    },
                    new SpRecCeremoniaTitulacionEstadoAlumnosResult
                    {
                        Cod_Alumno = "A2", Periodo = "2024", Nombre = "BETO DIAZ", Rut = "2-7",
                        Mencion = "ME", Estado = "CONFIRMADO", Fecha = "02-01-2024 10:00",
                    },
                    new SpRecCeremoniaTitulacionEstadoAlumnosResult
                    {
                        Cod_Alumno = "A1", Periodo = "2024", Nombre = "ANA PEREZ", Rut = "1-9",
                        Mencion = "MA", Estado = "PENDIENTE", Fecha = "01-01-2024 10:00",
                    },
                },
                "IICG" => new[]
                {
                    new SpRecCeremoniaTitulacionEstadoAlumnosResult
                    {
                        Cod_Alumno = "A3", Periodo = "2024", Nombre = "CARLA SOTO", Rut = "3-5",
                        Mencion = "NA", Estado = "CONFIRMADO", Fecha = "03-01-2024 10:00",
                    },
                },
                _ => [],
            };
            return Task.FromResult<List<SpRecCeremoniaTitulacionEstadoAlumnosResult>?>(rows.ToList());
        }
    }
}
