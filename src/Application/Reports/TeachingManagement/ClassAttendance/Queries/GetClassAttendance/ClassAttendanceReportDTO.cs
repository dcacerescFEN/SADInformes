namespace Application.Reports.TeachingManagement.ClassAttendance.Queries.GetClassAttendance;

public sealed record ClassAttendanceReportDTO(ClassAttendanceRowDTO[] Rows, int Total);
