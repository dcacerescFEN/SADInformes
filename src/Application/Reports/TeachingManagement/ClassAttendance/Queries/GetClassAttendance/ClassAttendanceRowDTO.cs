namespace Application.Reports.TeachingManagement.ClassAttendance.Queries.GetClassAttendance;

public sealed record ClassAttendanceRowDTO(
    int Id, DateOnly Date, TimeOnly Time, string Room, string Professor, bool Attended, string? Observation,
    string User, string Type, string Subject, string Course, string School, string Version);
