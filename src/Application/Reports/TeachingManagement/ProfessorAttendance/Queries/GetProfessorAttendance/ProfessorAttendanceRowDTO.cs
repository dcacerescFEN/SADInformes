namespace Application.Reports.TeachingManagement.ProfessorAttendance.Queries.GetProfessorAttendance;

public sealed record ProfessorAttendanceRowDTO(
    string? DateRange, string TeacherCode, string? Teacher, string? Course,
    int? ScheduledClasses, int? Attendance, decimal? AttendancePercentage, string School);
