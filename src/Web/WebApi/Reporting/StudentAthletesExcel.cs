using System.Globalization;
using System.Text;
using Application.Reports.Others.StudentAthletes.Queries.GetAcademicStudentAthletes;
using Application.Reports.Others.StudentAthletes.Queries.GetStudentAthletes;

namespace WebApi.Reporting;

internal static class StudentAthletesExcel
{
    private static readonly string[] Headers =
    [
        "1er Apellido", "2do Apellido", "Nombre", "RUT", "Código Estudiante", "Carrera",
        "Deporte", "Tipo Ingreso", "Nivel Deportivo", "Correo FEN",
    ];

    private static readonly (string Header, Func<AcademicStudentAthleteRowDTO, int> Value)[] AcademicColumns =
    [
        ("Créditos en Carga", row => row.LoadedCredits),
        ("Créditos Aprobados Semestre", row => row.PassedCredits),
        ("Créditos Reprobados Actuales", row => row.FailedCredits),
        ("Ramos en Repitencia", row => row.RepeatedCourses),
        ("Solicitudes de Permanencia", row => row.PermanenceRequests),
    ];

    public static byte[] Create(StudentAthletesDTO report, DateTime generatedAt) =>
        TextWorkbook.CreateSheets(
            new("Resumen", null, Summary("Alumnos deportistas", report.PeriodLabel, report.Discipline,
                report.Rows.Count, report.UniqueStudents, generatedAt)),
            new("Deportistas", Headers, report.Rows.Select(Cells), Filter: true));

    public static byte[] Create(AcademicStudentAthletesDTO report, DateTime generatedAt)
    {
        var summary = Summary("Alumnos deportistas con indicadores académicos", report.PeriodLabel, report.Discipline,
            report.Rows.Count, report.UniqueStudents, generatedAt)
            .Concat(AcademicColumns.Select(column => new object?[]
            {
                "Total " + column.Header,
                report.Rows.Sum(row => (long)column.Value(row)),
            }));
        var headers = Headers.Concat(AcademicColumns.Select(column => column.Header)).ToArray();
        var detail = report.Rows.Select(row => Cells(row.Athlete)
            .Concat(AcademicColumns.Select(column => (object?)column.Value(row))).ToArray());

        return TextWorkbook.CreateSheets(
            new("Resumen", null, summary),
            new("DeportistasAcademicos", headers, detail, Filter: true));
    }

    public static string FileName(string period, string? discipline, bool academic = false)
    {
        var prefix = academic ? "AlumnosDeportistasAcademicos" : "AlumnosDeportistas";
        var suffix = discipline is null ? "" : "-" + FilePart(discipline);
        return $"{prefix}-{FilePart(period)}{suffix}.xlsx";
    }

    private static IReadOnlyList<object?>[] Summary(
        string title, string period, string discipline, int records, int students, DateTime generatedAt) =>
    [
        ["Informe", title],
        ["Período académico", period],
        ["Disciplina", discipline],
        ["Fecha de generación", generatedAt.ToString("dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture)],
        ["Registros", records],
        ["Numero de Estudiantes", students],
    ];

    private static object?[] Cells(StudentAthleteRowDTO row) =>
    [
        row.FirstLastName, row.SecondLastName, row.Name, row.Rut, row.StudentCode, row.Career,
        row.Sport, row.EntryType, row.AthleticLevel, row.Email,
    ];

    private static string FilePart(string value) => new string(value.Normalize(NormalizationForm.FormD)
        .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
        .Select(character => char.IsAsciiLetterOrDigit(character) ? character : '-')
        .ToArray()).Trim('-');
}
