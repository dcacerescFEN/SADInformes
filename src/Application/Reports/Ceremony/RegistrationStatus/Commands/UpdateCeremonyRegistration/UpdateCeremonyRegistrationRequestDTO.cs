namespace Application.Reports.Ceremony.RegistrationStatus.Commands.UpdateCeremonyRegistration;

public sealed record UpdateCeremonyRegistrationRequestDTO(
    string Period,
    string StudentCode,
    string StudentType,
    string Mention,
    string State,
    string? UpdateNumber);
