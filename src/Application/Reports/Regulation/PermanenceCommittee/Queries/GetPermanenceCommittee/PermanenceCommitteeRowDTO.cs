namespace Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommittee;

/// <summary>Una fila del informe, con las columnas que muestra la tabla y la exportación.</summary>
/// <remarks><c>ObservationAudit</c> es el historial de observaciones (tooltip del legacy).</remarks>
public sealed record PermanenceCommitteeRowDTO(
    string StudentCode,
    string RequestCode,
    string CausalPeriod,
    string Name,
    string EntryYear,
    string Career,
    int ApprovedCredits,
    int FailedCredits,
    decimal WeightedAverage,
    decimal RelativePosition,
    decimal Fr,
    string Resolution,
    string Authority,
    string Observation,
    string ObservationAudit,
    string CommitteeDate,
    string UpdatedAt);
