namespace Application.Reports.Accreditation.DepartmentPublications.Queries.GetDepartmentPublications;

public sealed record DepartmentPublicationRowDTO(string Year, IReadOnlyList<int> Values);

public sealed record DepartmentPublicationsDTO(
    IReadOnlyList<string> Departments, IReadOnlyList<string> Metrics,
    IReadOnlyList<DepartmentPublicationRowDTO> Rows, IReadOnlyList<long> Totals);
