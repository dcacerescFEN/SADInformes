using System.Globalization;
using Application.Reports.TeachingManagement.TeachingLoad.Queries.GetTeachingLoad;

namespace WebApi.Reporting;

public static class TeachingLoadExcel
{
    private static readonly string[] Headers =
    [
        "Nombre profesor", "Departamento", "Categoría", "Jerarquía", "Horas", "AQ/PQ",
        "Pregrado CCA", "Pregrado CFCA", "Pregrado Ev. 1-3-4", "Pregrado Ev. 1-12",
        "Postgrado Full-Time CA", "Postgrado Full-Time CFCA", "Postgrado Full-Time Ev. 1-3-4", "Postgrado Full-Time Ev. 1-12",
        "Postgrado Executive CA", "Postgrado Executive CFCA", "Postgrado Executive Ev. 1-3-4", "Postgrado Executive Ev. 1-12",
        "Total CA FEN", "Total fuera de la carga FEN", "PRJ ISI", "PRJ internacional no ISI", "OCI", "Total publicaciones",
    ];

    public static byte[] Create(IEnumerable<TeachingLoadRowDTO> rows) =>
        TextWorkbook.Create("Cargas Docentes", Headers, rows.Select(row => new string?[]
        {
            row.Teacher, row.Department, row.Category, row.Rank,
            row.Hours?.ToString(CultureInfo.InvariantCulture), row.Accreditation,
            Number(row.UndergraduateLoad), Number(row.UndergraduateOutsideLoad),
            Number(row.UndergraduateEval134), Number(row.UndergraduateEval12),
            Number(row.FullTimeLoad), Number(row.FullTimeOutsideLoad), Number(row.FullTimeEval134), Number(row.FullTimeEval12),
            Number(row.ExecutiveLoad), Number(row.ExecutiveOutsideLoad), Number(row.ExecutiveEval134), Number(row.ExecutiveEval12),
            Number(row.TotalLoad), Number(row.TotalOutsideLoad), row.PrjIsi.ToString(CultureInfo.InvariantCulture),
            row.PrjInternationalNonIsi.ToString(CultureInfo.InvariantCulture), row.Oci.ToString(CultureInfo.InvariantCulture),
            row.Publications.ToString(CultureInfo.InvariantCulture),
        }));

    private static string? Number(double? value) => value?.ToString("0.##", CultureInfo.InvariantCulture);
}
