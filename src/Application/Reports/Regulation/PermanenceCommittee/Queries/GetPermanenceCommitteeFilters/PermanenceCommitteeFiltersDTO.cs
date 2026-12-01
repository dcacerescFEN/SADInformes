namespace Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommitteeFilters;

public sealed record PermanenceCommitteeFiltersDTO(
    IReadOnlyList<PermanenceCommitteeOptionDTO> Periods,
    IReadOnlyList<PermanenceCommitteeOptionDTO> Years,
    IReadOnlyList<PermanenceCommitteeOptionDTO> Careers);
