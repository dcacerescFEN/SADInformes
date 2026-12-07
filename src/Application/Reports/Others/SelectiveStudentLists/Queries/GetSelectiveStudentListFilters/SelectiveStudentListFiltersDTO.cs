namespace Application.Reports.Others.SelectiveStudentLists.Queries.GetSelectiveStudentListFilters;

public sealed record SelectiveStudentListOptionDTO(string Value, string Text);

public sealed record SelectiveStudentListFiltersDTO(
    IReadOnlyList<SelectiveStudentListOptionDTO> StudentTypes,
    IReadOnlyList<SelectiveStudentListOptionDTO> Situations,
    IReadOnlyList<SelectiveStudentListOptionDTO> Periods,
    IReadOnlyList<SelectiveStudentListOptionDTO> Majors,
    IReadOnlyList<SelectiveStudentListOptionDTO> Fields,
    string? StudentType,
    bool ShowsMajor);
