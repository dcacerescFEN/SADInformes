namespace Application.Reports.Others.SportsTeamStudents.Queries.GetSportsTeamStudentFilters;

public sealed record SportsTeamStudentOptionDTO(string Value, string Text);

public sealed record SportsTeamStudentFiltersDTO(
    IReadOnlyList<SportsTeamStudentOptionDTO> Periods,
    IReadOnlyList<SportsTeamStudentOptionDTO> Teams,
    string DefaultPeriod, string DefaultTeam);
