namespace Application.Reports.TeachingManagement.ClassAttendance.Common;

public sealed record ClassAttendanceFilterDTO(
    string? Sector, string? From, string? To, string? School, string? CourseStatus, bool PendingOnly = false);
