namespace Application.Reports.Accreditation.DepartmentFacultyProduction.Common;

internal static class FacultyProductionDepartments
{
    public static readonly IReadOnlyList<(string Value, string Text)> Options =
    [
        ("DEPARTAMENTO", "Todos"),
        ("SINDEPARTAMENTO", "Otros sin departamento"),
        ("DEPARTAMENTO DE ADMINISTRACIÓN", "Departamento de Administración"),
        ("DEPARTAMENTO DE CONTROL DE GESTIÓN Y SISTEMAS DE INFORMACIÓN", "Departamento de Control de Gestión y Sistemas de Información"),
        ("DEPARTAMENTO DE ECONOMÍA", "Departamento de Economía"),
    ];
}
