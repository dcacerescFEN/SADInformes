namespace Application.Reports.NexoComunicacion.UndergraduateProfessors.Queries.GetUndergraduateProfessors;

public sealed record UndergraduateProfessorRowDTO(
    string FirstName, string MiddleName, string FirstSurname, string SecondSurname, string? Username,
    string? InstitutionalEmail, string PersonalEmail, string CourseCode, string SectionCode, string StudentType);

public sealed record UndergraduateProfessorsDTO(IReadOnlyList<UndergraduateProfessorRowDTO> Rows);
