namespace Application.Reports.Cadfpreg.TeacherPayroll.Queries.GetTeacherPayroll;

public sealed record TeacherPayrollRowDTO(
    string Rut, string FirstName, string? MiddleName, string FirstSurname, string? SecondSurname,
    string Email, string? Degree, string Department, string Rank, string Period, TeacherPayrollCourseDTO[] Courses);
