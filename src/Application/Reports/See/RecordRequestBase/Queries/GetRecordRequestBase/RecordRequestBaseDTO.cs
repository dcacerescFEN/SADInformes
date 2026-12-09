namespace Application.Reports.See.RecordRequestBase.Queries.GetRecordRequestBase;

public sealed record RecordRequestBaseRowDTO(
    string Period, string? CourseName, string CourseCode, string SectionCode, string ExamDate,
    string ManualExamDate, string Deadline, int EnrollmentCount, int PendingCount, string? Professor,
    string InstitutionalEmail, string PersonalEmail);

public sealed record RecordRequestBaseDTO(IReadOnlyList<RecordRequestBaseRowDTO> Rows);
