namespace Application.Reports.Accreditation.DepartmentFacultyProduction.Queries.GetDepartmentFacultyProductionFilters;

public sealed record DepartmentFacultyProductionOptionDTO(string Value, string Text);
public sealed record DepartmentFacultyProductionFiltersDTO(
    IReadOnlyList<string> Years, IReadOnlyList<DepartmentFacultyProductionOptionDTO> Departments);
