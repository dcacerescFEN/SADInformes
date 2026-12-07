namespace Application.Reports.TeachingManagement.ClassAttendance.Commands.UpdateClassAttendance;

public sealed record ClassAttendanceChangeDTO(int Id, bool Attended, string? Observation, string? Version);
