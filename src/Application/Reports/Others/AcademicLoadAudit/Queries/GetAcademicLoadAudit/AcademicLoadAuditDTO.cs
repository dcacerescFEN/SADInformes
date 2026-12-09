namespace Application.Reports.Others.AcademicLoadAudit.Queries.GetAcademicLoadAudit;

public sealed record AcademicLoadAuditRowDTO(
    string? Period, string CourseCode, string? CourseName, string? CourseNameEnglish,
    string? SectionCode, string? ProfessorCode, string? ProfessorName, string PreviousLoad,
    string CurrentLoad, string? Username, DateTime? UpdatedAt);

public sealed record AcademicLoadAuditDTO(IReadOnlyList<AcademicLoadAuditRowDTO> Rows);
