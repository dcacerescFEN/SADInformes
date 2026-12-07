namespace Application.Reports.TeachingManagement.RoomUsage.Queries.GetRoomUsage;

public sealed record RoomUsageRowDTO(
    DateTime Date, string? Course, string Type, string Room, int? ScheduledClasses,
    int? Attendance, decimal? AttendancePercentage, string School);
