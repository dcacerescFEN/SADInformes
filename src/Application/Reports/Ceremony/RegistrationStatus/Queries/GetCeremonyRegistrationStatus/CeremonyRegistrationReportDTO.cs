namespace Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationStatus;

public sealed record CeremonyRegistrationReportDTO(
    string Period,
    string State,
    IReadOnlyList<string> Careers,
    IReadOnlyList<CeremonyRegistrationRowDTO> Rows,
    IReadOnlyDictionary<string, int> Counts);
