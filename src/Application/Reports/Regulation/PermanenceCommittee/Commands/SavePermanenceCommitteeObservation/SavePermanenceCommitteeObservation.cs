using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.PermanenceCommittee.Common;
using Domain.Common;

namespace Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommitteeObservation;

/// <summary>
/// Graba o limpia la observación de un alumno sin tocar la resolución, la
/// autoridad ni la fecha del comité: usa solo
/// <c>spIns_ObservacionComitePermanenciaResolucion</c>.
/// </summary>
public sealed record SavePermanenceCommitteeObservation(
    SavePermanenceCommitteeObservationRequestDTO Request, string? User)
    : IRequest<ApiResponse<SavePermanenceCommitteeObservationResultDTO>>;

public sealed class SavePermanenceCommitteeObservationHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<
        SavePermanenceCommitteeObservation,
        ApiResponse<SavePermanenceCommitteeObservationResultDTO>>
{
    /// <summary>Resultados de <c>spIns_ObservacionComitePermanenciaResolucion</c>.</summary>
    private const int Inserted = 1;
    private const int Duplicate = 0;
    private const int FirstEmpty = -1;

    public async Task<ApiResponse<SavePermanenceCommitteeObservationResultDTO>> Handle(
        SavePermanenceCommitteeObservation request, CancellationToken cancellationToken)
    {
        var requestCode = PermanenceCommitteeRules.RequestCode(request.Request.CodSolicitud);
        var studentCode = PermanenceCommitteeRules.StudentCode(request.Request.CodAlumno);
        var causalPeriod = PermanenceCommitteeRules.Period(request.Request.PeriodoCausal);
        var observation = PermanenceCommitteeRules.Observation(request.Request.Observacion);

        var result = await procedures.SpIns_ObservacionComitePermanenciaResolucionAsync(
            requestCode.Length > 0 ? requestCode : null, studentCode, causalPeriod,
            observation, PermanenceCommitteeRules.Text(request.User),
            cancellationToken: cancellationToken);

        return responses.Success(
            new SavePermanenceCommitteeObservationResultDTO(result, Message(result)));
    }

    private static string Message(int result) => result switch
    {
        Inserted => "Se guardó la observación.",
        Duplicate => "La observación ya estaba registrada.",
        FirstEmpty => "La observación inicial no puede estar vacía.",
        _ => "No fue posible guardar la observación.",
    };
}
