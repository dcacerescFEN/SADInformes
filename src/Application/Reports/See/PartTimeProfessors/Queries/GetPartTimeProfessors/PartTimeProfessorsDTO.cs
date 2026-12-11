namespace Application.Reports.See.PartTimeProfessors.Queries.GetPartTimeProfessors;

public sealed record PartTimeProfessorsDTO(string Period, IReadOnlyList<PartTimeProfessorRowDTO> Rows);

public sealed record PartTimeProfessorRowDTO(string PersonCode, string FirstName, string MiddleName,
    string FirstLastName, string SecondLastName, string FenEmail, string PersonalEmail);
