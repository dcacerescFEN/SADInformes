namespace Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommitteeObservation;

/// <summary>
/// Cuerpo del guardado de una observación aislada. El usuario no viaja en el
/// cuerpo: lo toma el endpoint del contexto autenticado.
/// </summary>
public sealed record SavePermanenceCommitteeObservationRequestDTO(
    string? CodSolicitud,
    string? CodAlumno,
    string? PeriodoCausal,
    string? Observacion);
