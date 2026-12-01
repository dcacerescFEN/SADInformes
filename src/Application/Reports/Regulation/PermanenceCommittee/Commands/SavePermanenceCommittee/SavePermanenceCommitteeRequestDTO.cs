namespace Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommittee;

/// <summary>
/// Cuerpo del guardado de la evaluación del comité. El usuario no viaja en el
/// cuerpo: lo toma el endpoint del contexto autenticado.
/// </summary>
public sealed record SavePermanenceCommitteeRequestDTO(
    IReadOnlyList<SavePermanenceCommitteeItemDTO>? Items);

public sealed record SavePermanenceCommitteeItemDTO(
    string? CodSolicitud,
    string? CodAlumno,
    string? PeriodoCausal,
    string? FechaComite,
    string? Resolucion,
    string? Autoridad,
    string? Observacion);
