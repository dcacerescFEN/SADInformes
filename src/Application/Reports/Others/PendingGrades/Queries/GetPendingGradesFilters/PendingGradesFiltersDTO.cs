namespace Application.Reports.Others.PendingGrades.Queries.GetPendingGradesFilters;

public sealed record PendingGradesOptionDTO(string Value, string Text);

public sealed record PendingGradesFiltersDTO(
    IReadOnlyList<PendingGradesOptionDTO> Periods,
    IReadOnlyList<PendingGradesOptionDTO> Executives,
    string? DefaultExecutive);
