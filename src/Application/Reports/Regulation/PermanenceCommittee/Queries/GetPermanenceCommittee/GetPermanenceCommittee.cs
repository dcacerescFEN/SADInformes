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

        var rows = new PermanenceCommitteeRowDTO[data.Count];
        for (var index = 0; index < data.Count; index++)
        {
            var row = data[index];
            var studentCode = PermanenceCommitteeRules.Text(row.Cod_Alumno);
            var causalPeriod = PermanenceCommitteeRules.Text(row.PeriodoCausal);
            var indicators = await procedures.SpRec_AlumnoIndicadoresTabularAsync(
                studentCode, cancellationToken: cancellationToken) ?? [];
            var (approved, failed, average) = Indicators(indicators,
                row.CreditosAprobados ?? 0, row.CreditosReprobados ?? 0,
                row.PromedioPonderado ?? 0);
            var priority = await context.Alumnos.AsNoTracking()
                .Where(student => student.CodAlumno == studentCode)
                .Select(student => new
                {
                    student.PosicionRelativa,
                    student.FactorRendimiento,
                })
                .FirstOrDefaultAsync(cancellationToken);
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

    private static (int Approved, int Failed, decimal Average) Indicators(
        IReadOnlyList<Domain.Entities.Sad.Sp.SpRecAlumnoIndicadoresTabularResult> rows,
        int fallbackApproved, int fallbackFailed, decimal fallbackAverage)
    {
        var approved = (decimal?)null;
        var failed = (decimal?)null;
        var average = (decimal?)null;
        foreach (var row in rows)
        {
            var indicator = PermanenceCommitteeRules.Text(row.Indicador).ToUpperInvariant();
            if (indicator == "PROMEDIO")
            {
                average = row.AproCurRep;
            }
            else if (indicator.StartsWith("CREDITO", StringComparison.Ordinal))
            {
                approved = row.AproCur;
                failed = row.Rep;
            }
            else if (approved is null && failed is null && indicator == "UD")
            {
                approved = row.AproCur;
                failed = row.Rep;
            }
        }

        return (
            (int)(approved ?? fallbackApproved),
            (int)(failed ?? fallbackFailed),
            average ?? fallbackAverage);
    }
}
