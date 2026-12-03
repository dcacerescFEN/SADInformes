namespace Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyStudents;

public sealed record CeremonyStudentDTO(
    string StudentCode,
    string Name,
    string Rut,
    string Email,
    string StudentType,
    string Mention,
    string Average,
    string Promotion,
    string CeremonyState);
