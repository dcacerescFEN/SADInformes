namespace Application.Reports.Others.ExtracurricularOrganizations.Queries.GetExtracurricularOrganizationFilters;

public sealed record ExtracurricularOrganizationOptionDTO(string Value, string Text);

public sealed record ExtracurricularOrganizationFiltersDTO(
    IReadOnlyList<ExtracurricularOrganizationOptionDTO> Organizations,
    IReadOnlyList<ExtracurricularOrganizationOptionDTO> Periods);
