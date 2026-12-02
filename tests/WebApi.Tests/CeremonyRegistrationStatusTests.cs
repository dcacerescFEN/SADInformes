using Application.Common.Interfaces;
using Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationFilters;
using Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationStatus;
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
