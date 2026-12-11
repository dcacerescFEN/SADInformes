namespace Application.Reports.Others.StudentAthletes.Queries.GetStudentAthletes;

public sealed record StudentAthletesDTO(
    IReadOnlyList<StudentAthleteRowDTO> Rows, int UniqueStudents, string DefaultPhotoUrl, string Discipline, string PeriodLabel);

public sealed record StudentAthleteRowDTO(
    string FirstLastName, string SecondLastName, string Name, string PhotoUrl, string Rut, string StudentCode,
    string Career, string Sport, string EntryType, string? AthleticLevel, string Email);
