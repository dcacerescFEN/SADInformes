namespace Application.Reports.Ceremony.RegistrationSummary.Queries.GetCeremonyRegistrationSummary;

public sealed record CeremonyRegistrationSummaryDTO(
    string Period,
    IReadOnlyList<CeremonyRegistrationSummaryRowDTO> Rows,
    int Total);
