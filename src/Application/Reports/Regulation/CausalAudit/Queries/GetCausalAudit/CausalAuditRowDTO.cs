namespace Application.Reports.Regulation.CausalAudit.Queries.GetCausalAudit;

public sealed record CausalAuditRowDTO(
    string StudentCode,
    string Name,
    string Career,
    string AcademicSituation,
    string CausalPeriod,
    string AuditStatus,
    string ConfirmedBy,
    string ConfirmedAt);
