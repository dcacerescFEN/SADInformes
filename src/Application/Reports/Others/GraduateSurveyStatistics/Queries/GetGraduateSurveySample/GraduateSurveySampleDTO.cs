namespace Application.Reports.Others.GraduateSurveyStatistics.Queries.GetGraduateSurveySample;

public sealed record GraduateSurveySampleRowDTO(string? Type, int Sample, int Incomplete, int Completed);
public sealed record GraduateSurveySampleDTO(
    IReadOnlyList<GraduateSurveySampleRowDTO> Rows, GraduateSurveySampleRowDTO Totals);
