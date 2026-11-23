namespace Application.Reports.Regulation.CausalAudit.Queries.GetCausalAuditFilters;

public sealed record CausalAuditFiltersDTO(
    IReadOnlyList<CausalAuditOptionDTO> Periods,
    IReadOnlyList<CausalAuditOptionDTO> Careers,
    IReadOnlyList<CausalAuditOptionDTO> States);
