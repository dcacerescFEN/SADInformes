using System.Globalization;
using Application.Reports.TeachingManagement.RoomUsage.Queries.GetRoomUsage;

namespace WebApi.Reporting;

public static class RoomUsageExcel
{
    private static readonly string[] Headers =
    [
        "Fecha", "Cátedra", "Tipo", "Sala", "Clases programadas",
        "Asistencia", "Porcentaje de asistencia", "Escuela",
    ];

    public static byte[] Create(IEnumerable<RoomUsageRowDTO> rows) =>
        TextWorkbook.Create("Uso de Salas", Headers, rows.Select(row => new string?[]
        {
            row.Date.ToString("dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture),
            row.Course, row.Type, row.Room,
            row.ScheduledClasses?.ToString(CultureInfo.InvariantCulture),
            row.Attendance?.ToString(CultureInfo.InvariantCulture),
            row.AttendancePercentage?.ToString("0.00", CultureInfo.InvariantCulture),
            row.School,
        }));
}
