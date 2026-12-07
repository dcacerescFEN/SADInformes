namespace Application.Reports.TeachingManagement.ClassAttendance.Queries.GetClassAttendanceFilters;

public sealed record ClassAttendanceOptionsDTO(ClassAttendanceSectorDTO[] Sectors, bool CanEdit);
