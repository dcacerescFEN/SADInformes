using Application.Reports.Others.StudentAthletes.Queries.GetStudentAthletes;

namespace Application.Reports.Others.StudentAthletes.Queries.GetAcademicStudentAthletes;

public sealed record AcademicStudentAthletesDTO(IReadOnlyList<AcademicStudentAthleteRowDTO> Rows,
    int UniqueStudents, string DefaultPhotoUrl, string Discipline, string PeriodLabel);

public sealed record AcademicStudentAthleteRowDTO(StudentAthleteRowDTO Athlete,
    int LoadedCredits, int PassedCredits, int FailedCredits, int RepeatedCourses, int PermanenceRequests);
