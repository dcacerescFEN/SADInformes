using System.Globalization;
using Application.Reports.TeachingManagement.ProfessorAttendance.Queries.GetProfessorAttendance;

namespace WebApi.Reporting;

public static class ProfessorAttendanceExcel
{
    private static readonly string[] Headers =
    [
        "Fecha", "Código profesor", "Profesor", "Cátedra",
        "Clases programadas", "Asistencia", "Porcentaje de asistencia", "Escuela",
    ];

    public static byte[] Create(IEnumerable<ProfessorAttendanceRowDTO> rows) =>
        TextWorkbook.Create("Asistencia Profesor", Headers, rows.Select(row => new string?[]
        {
            row.DateRange, row.TeacherCode, row.Teacher, row.Course,
            row.ScheduledClasses?.ToString(CultureInfo.InvariantCulture),
            row.Attendance?.ToString(CultureInfo.InvariantCulture),
            row.AttendancePercentage?.ToString("0.00", CultureInfo.InvariantCulture),
            row.School,
        }));
}
