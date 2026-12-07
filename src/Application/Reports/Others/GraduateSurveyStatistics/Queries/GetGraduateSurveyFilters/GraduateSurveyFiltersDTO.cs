namespace Application.Reports.Others.GraduateSurveyStatistics.Queries.GetGraduateSurveyFilters;

public sealed record GraduateSurveyPeriodDTO(string Value, string Text);
public sealed record GraduateSurveySectionOptionDTO(string Key, string Name, string Group);
public sealed record GraduateSurveyFiltersDTO(
    IReadOnlyList<GraduateSurveyPeriodDTO> Periods,
    IReadOnlyList<string> Careers,
    IReadOnlyList<GraduateSurveySectionOptionDTO> Sections);
