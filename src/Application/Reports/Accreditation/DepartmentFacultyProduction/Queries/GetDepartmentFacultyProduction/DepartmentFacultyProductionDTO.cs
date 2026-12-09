namespace Application.Reports.Accreditation.DepartmentFacultyProduction.Queries.GetDepartmentFacultyProduction;

public sealed record DepartmentFacultyProductionRowDTO(string Year, IReadOnlyList<long> Values);

public sealed record DepartmentFacultyProductionDTO(
    IReadOnlyList<string> Metrics, IReadOnlyList<DepartmentFacultyProductionRowDTO> Rows, IReadOnlyList<long> Totals);
