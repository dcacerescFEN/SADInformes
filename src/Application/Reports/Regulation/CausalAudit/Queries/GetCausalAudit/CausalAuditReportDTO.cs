namespace Application.Reports.Regulation.CausalAudit.Queries.GetCausalAudit;

public sealed record CausalAuditReportDTO(
    string Period,
    string Career,
    string State,
    CausalAuditRowDTO[] Rows);
