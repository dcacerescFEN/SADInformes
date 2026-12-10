namespace Application.Reports.See.PendingRecords.Queries.GetPendingRecords;

public sealed record PendingRecordRowDTO(
    string Period, string CourseCode, string SectionCode, string? CourseName, int PendingCount, int NonPendingCount);

public sealed record PendingRecordsDTO(IReadOnlyList<PendingRecordRowDTO> Rows);
