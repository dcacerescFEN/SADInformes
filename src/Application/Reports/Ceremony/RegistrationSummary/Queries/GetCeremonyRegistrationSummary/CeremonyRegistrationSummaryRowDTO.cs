namespace Application.Reports.Ceremony.RegistrationSummary.Queries.GetCeremonyRegistrationSummary;

public sealed record CeremonyRegistrationSummaryRowDTO(
    string Career, string Mention, string State, int Students);
