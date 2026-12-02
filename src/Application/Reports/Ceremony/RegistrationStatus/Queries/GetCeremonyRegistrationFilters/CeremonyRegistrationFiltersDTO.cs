namespace Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationFilters;

public sealed record CeremonyRegistrationFiltersDTO(
    IReadOnlyList<CeremonyRegistrationOptionDTO> Periods,
    IReadOnlyList<CeremonyRegistrationOptionDTO> Careers,
    IReadOnlyList<string> States);
