namespace Application.Reports.Others.GraduateSurveyStatistics.Queries.GetGraduateSurveySection;

public sealed record GraduateSurveySectionDTO(IReadOnlyList<GraduateSurveyTableDTO> Tables);

public sealed record GraduateSurveyTableDTO(
    string? Title, IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<string?>> Rows);
