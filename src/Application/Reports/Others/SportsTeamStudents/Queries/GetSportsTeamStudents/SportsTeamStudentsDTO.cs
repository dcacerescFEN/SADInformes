namespace Application.Reports.Others.SportsTeamStudents.Queries.GetSportsTeamStudents;

public sealed record SportsTeamStudentRowDTO(
    string? Name, string PhotoUrl, string? Period, string? Team, string StudentCode, string Career,
    string Situation, int? ApprovedUnits, int? FailedUnits, string PreviousPeriod,
    decimal? PreviousAverage, decimal? CumulativeAverage);

public sealed record SportsTeamStudentsDTO(
    IReadOnlyList<SportsTeamStudentRowDTO> Rows, string DefaultPhotoUrl);
