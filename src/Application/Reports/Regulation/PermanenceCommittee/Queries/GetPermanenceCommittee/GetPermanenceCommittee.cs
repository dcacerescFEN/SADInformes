using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.PermanenceCommittee.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommittee;

public sealed record GetPermanenceCommittee(string? Period, string? EntryYear, string? Career)
    : IRequest<ApiResponse<PermanenceCommitteeReportDTO>>;

public sealed class GetPermanenceCommitteeHandler(
    ISadContextProcedures procedures, ISadContext context, IApiResponseService responses)
    : IRequestHandler<GetPermanenceCommittee, ApiResponse<PermanenceCommitteeReportDTO>>
{
    public async Task<ApiResponse<PermanenceCommitteeReportDTO>> Handle(
        GetPermanenceCommittee request, CancellationToken cancellationToken)
    {
        var period = PermanenceCommitteeRules.Period(request.Period);
        var entryYear = PermanenceCommitteeRules.EntryYear(request.EntryYear);
        var career = PermanenceCommitteeRules.Career(request.Career);

        var data = await procedures.SpRec_EvaluacionComitePermanenciaAsync(
            period, entryYear, career, cancellationToken: cancellationToken) ?? [];

        // El historial se consulta una sola vez para el período del informe; el período
        // vacío mantiene el comportamiento del legacy (todos los períodos causales).
        var history = await (period.Length == 0
                ? context.ComitePermanenciaObservaciones.AsNoTracking()
                : context.ComitePermanenciaObservaciones.AsNoTracking()
                    .Where(row => row.PeriodoCausal == period))
            .ToListAsync(cancellationToken);
        var audits = PermanenceCommitteeRules.ObservationAudits(history);
        var studentCodes = data
            .Select(row => PermanenceCommitteeRules.Text(row.Cod_Alumno))
            .Where(code => code.Length > 0)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        var priorities = await context.Alumnos.AsNoTracking()
            .Where(student => studentCodes.Contains(student.CodAlumno))
            .Select(student => new
            {
                student.CodAlumno,
                student.PosicionRelativa,
                student.FactorRendimiento,
            })
            .ToDictionaryAsync(student => student.CodAlumno, cancellationToken);

        var courses = await context.AlumnosCatedras.AsNoTracking()
            .Where(course => studentCodes.Contains(course.CodAlumno))
            .Select(course => new
            {
                course.CodAlumno,
                course.SitCatedra,
                course.Categoria,
                course.EstadoCatedra,
                course.Ud,
                course.Nota,
            })
            .ToListAsync(cancellationToken);
        var recognized = await context.ReprobadasReconocidas.AsNoTracking()
            .Where(row => studentCodes.Contains(row.CodAlumno))
            .ToDictionaryAsync(row => row.CodAlumno, row => row.CreditosReprobados,
                cancellationToken);
        var indicators = courses
            .GroupBy(course => course.CodAlumno, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group =>
            {
                var approved = group
                    .Where(course => course.SitCatedra == "APROBADA"
                        && course.Categoria != null && course.Categoria != "RECONOCIDA"
                        && (course.EstadoCatedra ?? "") != "EXTRACURRICULAR")
                    .Sum(course => course.Ud ?? 0);
                var failed = group
                    .Where(course => course.SitCatedra == "REPROBADA"
                        && (course.EstadoCatedra ?? "") != "EXTRACURRICULAR")
                    .Sum(course => course.Ud ?? 0);
                var graded = group
                    .Where(course => (course.SitCatedra == "APROBADA"
                            || course.SitCatedra == "REPROBADA")
                        && course.Nota.HasValue && course.EstadoCatedra == null)
                    .ToList();
                var units = graded.Sum(course => course.Ud ?? 0);
                var average = units == 0
                    ? 0m
                    : Math.Round(
                        graded.Sum(course => (course.Ud ?? 0) * (course.Nota ?? 0)) / units,
                        3, MidpointRounding.AwayFromZero);
                return (Approved: approved,
                    Failed: failed + recognized.GetValueOrDefault(group.Key), Average: average);
            }, StringComparer.Ordinal);

        var rows = new PermanenceCommitteeRowDTO[data.Count];
        for (var index = 0; index < data.Count; index++)
        {
            var row = data[index];
            var studentCode = PermanenceCommitteeRules.Text(row.Cod_Alumno);
            var causalPeriod = PermanenceCommitteeRules.Text(row.PeriodoCausal);
            var indicator = indicators.TryGetValue(studentCode, out var found)
                ? found
                : (Approved: 0, Failed: 0, Average: 0m);
            var (approved, failed, average) = indicator.Approved == 0 && indicator.Failed == 0
                && indicator.Average == 0m
                ? (row.CreditosAprobados ?? 0, row.CreditosReprobados ?? 0,
                    row.PromedioPonderado ?? 0)
                : indicator;
            priorities.TryGetValue(studentCode, out var priority);
            rows[index] = new PermanenceCommitteeRowDTO(
                studentCode,
                PermanenceCommitteeRules.Text(row.Cod_Solicitud),
                causalPeriod,
                PermanenceCommitteeRules.Text(row.Nombre),
                PermanenceCommitteeRules.Text(row.AnioIngreso),
                PermanenceCommitteeRules.CareerName(row.Tipo_Alumno),
                approved,
                failed,
                average,
                priority?.PosicionRelativa ?? row.PosicionRelativa ?? 0,
                priority?.FactorRendimiento ?? row.FR ?? 0,
                PermanenceCommitteeRules.Text(row.Resolucion),
                PermanenceCommitteeRules.Text(row.Autoridad),
                PermanenceCommitteeRules.Text(row.Observacion),
                audits.GetValueOrDefault((studentCode, causalPeriod), ""),
                PermanenceCommitteeRules.Text(row.FechaComite),
                PermanenceCommitteeRules.Text(row.FechaActualizacion));
        }

        return responses.Success(
            new PermanenceCommitteeReportDTO(period, entryYear, career, rows));
    }

}
