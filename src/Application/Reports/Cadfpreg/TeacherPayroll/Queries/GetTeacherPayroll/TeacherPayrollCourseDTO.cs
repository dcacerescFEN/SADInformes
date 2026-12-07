namespace Application.Reports.Cadfpreg.TeacherPayroll.Queries.GetTeacherPayroll;

public sealed record TeacherPayrollCourseDTO(
    string Code, string Section, string? Name, string Core, string Area, string Payment, double Hours, string OneClassPerWeek);
