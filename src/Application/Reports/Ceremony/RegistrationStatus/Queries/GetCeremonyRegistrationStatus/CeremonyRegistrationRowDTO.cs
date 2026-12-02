namespace Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationStatus;

public sealed record CeremonyRegistrationRowDTO(
    string StudentCode,
    string Name,
    string Rut,
    string StudentType,
    string Mention,
    string State,
    string FormDate,
    string EmailFen,
    string EmailPersonal,
    string Mobile,
    string Note,
    string UpdateNumber,
    string ResolutionDate,
    string Promotion,
    string UpdatedAt);
