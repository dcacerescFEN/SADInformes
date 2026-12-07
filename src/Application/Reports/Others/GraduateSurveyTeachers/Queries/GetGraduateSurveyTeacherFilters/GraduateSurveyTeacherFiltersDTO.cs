namespace Application.Reports.Others.GraduateSurveyTeachers.Queries.GetGraduateSurveyTeacherFilters;

public sealed record GraduateSurveyTeacherOptionDTO(string Value, string Text);

public sealed record GraduateSurveyTeacherFiltersDTO(
    IReadOnlyList<GraduateSurveyTeacherOptionDTO> Careers, IReadOnlyList<GraduateSurveyTeacherOptionDTO> Periods);
