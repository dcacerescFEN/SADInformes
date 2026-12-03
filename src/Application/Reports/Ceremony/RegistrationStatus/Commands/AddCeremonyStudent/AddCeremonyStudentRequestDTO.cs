namespace Application.Reports.Ceremony.RegistrationStatus.Commands.AddCeremonyStudent;

public sealed record AddCeremonyStudentRequestDTO(
    string? Period,
    string? Promotion,
    string? Career,
    string? StudentCode,
    string? Text);
