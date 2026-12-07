using Application.Reports.TeachingManagement.ClassAttendance.Common;

namespace Application.Reports.TeachingManagement.ClassAttendance.Commands.UpdateClassAttendance;

public sealed record UpdateClassAttendanceRequestDTO(ClassAttendanceFilterDTO? Filters, ClassAttendanceChangeDTO?[]? Changes);
