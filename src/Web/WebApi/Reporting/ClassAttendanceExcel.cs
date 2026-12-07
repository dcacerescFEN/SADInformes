using System.Globalization;
using Application.Reports.TeachingManagement.ClassAttendance.Queries.GetClassAttendance;

namespace WebApi.Reporting;

public static class ClassAttendanceExcel
{
    private static readonly string[] Headers =
    [
        "#", "Fecha", "Hora", "Sala", "Profesor", "Asistencia", "Observaciones", "Usuario",
        "Tipo", "Clase", "Cátedra", "Escuela",
    ];

    public static byte[] Create(IEnumerable<ClassAttendanceRowDTO> rows) =>
        TextWorkbook.Create("Asistencia de Clases", Headers, rows.Select((row, index) => new string?[]
        {
            (index + 1).ToString(CultureInfo.InvariantCulture),
            row.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
            row.Time.ToString("HH:mm", CultureInfo.InvariantCulture), row.Room, row.Professor,
            row.Attended ? "Sí" : "No", ObservationLabel(row.Observation), row.User,
            row.Type, row.Subject, row.Course, row.School,
        }));

    private static string? ObservationLabel(string? observation) => observation switch
    {
        "no_marcada" => "No marcada por operador",
        "ausencia" => "Ausente",
        "hall" => "Habría jornada en hall",
        "ayudante" => "Clase la haría el ayudante",
        "terreno" => "Clase sería en terreno",
        "error" => "Error en calendarización",
        "ayudante_profesor" => "Ayudantía la haría el profesor",
        "online" => "Clase online",
        _ => observation,
    };
}
