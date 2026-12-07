namespace Application.Reports.Others.PendingGrades.Queries.GetPendingGrades;

public sealed record PendingGradesRowDTO(
    string? Name, string StudentCode, string CourseCode, string? CourseName, string Section, string? Professors);

public sealed record PendingGradesDTO(IReadOnlyList<PendingGradesRowDTO> Rows);
