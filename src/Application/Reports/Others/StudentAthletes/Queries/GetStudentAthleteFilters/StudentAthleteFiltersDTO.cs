namespace Application.Reports.Others.StudentAthletes.Queries.GetStudentAthleteFilters;

public sealed record StudentAthleteFiltersDTO(
    IReadOnlyList<StudentAthletePeriodDTO> Periods, IReadOnlyList<StudentAthleteDisciplineDTO> Disciplines, string? DefaultPeriod);

public sealed record StudentAthletePeriodDTO(string Id, string Name);
public sealed record StudentAthleteDisciplineDTO(int Id, string Name);
