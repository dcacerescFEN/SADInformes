using System.Globalization;
using System.Text;
using Application.Reports.Others.StudentAthletes.Queries.GetStudentAthletes;

namespace WebApi.Reporting;

internal static class StudentAthletesExcel
{
    private static readonly string[] Headers =
    [
        "1er Apellido", "2do Apellido", "Nombre", "RUT", "Código Estudiante", "Carrera",
        "Deporte", "Tipo Ingreso", "Nivel Deportivo", "Correo FEN",
    ];

    public static byte[] Create(StudentAthletesDTO report, DateTime generatedAt)
    {
        IReadOnlyList<object?>[] summary =
        [
            ["Informe", "Alumnos deportistas"],
            ["Período académico", report.PeriodLabel],
            ["Disciplina", report.Discipline],
            ["Fecha de generación", generatedAt.ToString("dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture)],
            ["Registros", report.Rows.Count],
            ["Numero de Estudiantes", report.UniqueStudents],
        ];
        var details = report.Rows.Select(row => new string?[]
        {
            row.FirstLastName, row.SecondLastName, row.Name, row.Rut, row.StudentCode, row.Career,
            row.Sport, row.EntryType, row.AthleticLevel, row.Email,
        });

        return TextWorkbook.CreateSheets(
            new("Resumen", null, summary), new("Deportistas", Headers, details, Filter: true));
    }

    public static string FileName(string period, string? discipline)
    {
        var suffix = discipline is null ? "" : "-" + FilePart(discipline);
        return $"AlumnosDeportistas-{FilePart(period)}{suffix}.xlsx";
    }

    private static string FilePart(string value) => new string(value.Normalize(NormalizationForm.FormD)
        .Where(character => CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
        .Select(character => char.IsAsciiLetterOrDigit(character) ? character : '-')
        .ToArray()).Trim('-');
}
