namespace Application.Reports.Cadfpreg.TeacherPayroll.Queries.GetTeacherPayrollFilters;

public sealed record TeacherPayrollFiltersDTO(TeacherPayrollPeriodDTO[] Periods, string? DefaultPeriod);
