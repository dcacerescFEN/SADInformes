namespace Application.Reports.Others.GraduateSurveyTeachers.Queries.GetGraduateSurveyTeachers;

public sealed record GraduateSurveyTeacherSampleRowDTO(string Period, int Sample, int Completed);
public sealed record GraduateSurveyTeacherTotalsDTO(int Sample, int Completed);
public sealed record GraduateSurveyTeacherSampleDTO(
    IReadOnlyList<GraduateSurveyTeacherSampleRowDTO> Rows, GraduateSurveyTeacherTotalsDTO Totals);

public sealed record GraduateSurveyTeacherRowDTO(string Name, IReadOnlyList<int> Counts, int Total);
public sealed record GraduateSurveyTeacherRankingDTO(
    string Key, string Name, IReadOnlyList<string> Columns, IReadOnlyList<GraduateSurveyTeacherRowDTO> Rows);

public sealed record GraduateSurveyTeachersDTO(
    GraduateSurveyTeacherSampleDTO Sample, IReadOnlyList<GraduateSurveyTeacherRankingDTO> Rankings);
