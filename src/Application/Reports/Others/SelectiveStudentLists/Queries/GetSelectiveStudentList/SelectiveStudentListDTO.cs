namespace Application.Reports.Others.SelectiveStudentLists.Queries.GetSelectiveStudentList;

public sealed record SelectiveStudentListRequestDTO(
    string? StudentType, string? Situation, string? Major,
    string? EntryPeriod, string? GraduationPeriod, string? AttendedPeriod,
    string? NameFormat, IReadOnlyList<string?>? Fields);

public sealed record SelectiveStudentListColumnDTO(string Key, string Label);

public sealed record SelectiveStudentListDTO(
    IReadOnlyList<SelectiveStudentListColumnDTO> Columns,
    IReadOnlyList<IReadOnlyDictionary<string, string?>> Rows);
