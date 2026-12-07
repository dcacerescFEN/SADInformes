using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Domain.Entities.Sad.Tables.dbo;

namespace Application.Reports.TeachingManagement.ClassAttendance.Common;

internal sealed record ClassAttendanceRange(
    string Sector, DateTime From, DateTime Until, string School, bool CurrentOnly)
{
    public static ClassAttendanceRange Parse(ClassAttendanceFilterDTO filters)
    {
        if (!DateOnly.TryParseExact(filters.From, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var from)
            || !DateOnly.TryParseExact(filters.To, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var to)
            || from < new DateOnly(1753, 1, 1) || to < from || to == DateOnly.MaxValue)
            throw new ArgumentException("Selecciona un rango de fechas válido.");

        var sector = string.IsNullOrWhiteSpace(filters.Sector) ? "TODOS" : filters.Sector.Trim();
        if (sector.Length > 50 || sector.Any(char.IsControl))
            throw new ArgumentException("El sector seleccionado no es válido.");

        var school = filters.School?.Trim().ToUpperInvariant() ?? "";
        if (school is not ("" or "PREGRADO" or "POSTGRADO"))
            throw new ArgumentException("La escuela seleccionada no es válida.");

        var status = string.IsNullOrWhiteSpace(filters.CourseStatus) ? "inProgress" : filters.CourseStatus.Trim();
        if (status is not ("all" or "inProgress"))
            throw new ArgumentException("El estado del curso no es válido.");

        return new(sector, from.ToDateTime(TimeOnly.MinValue), to.AddDays(1).ToDateTime(TimeOnly.MinValue),
            school, status == "inProgress");
    }
}

internal static class ClassAttendanceRules
{
    public const string Pending = "no_marcada";

    public static bool IsObservation(string? value) =>
        value is "ausencia" or "hall" or "ayudante" or "terreno" or "error" or "ayudante_profesor" or "online";

    public static string? DisplayObservation(AsistenciaClase? mark) =>
        mark?.Asistencia != true && string.IsNullOrWhiteSpace(mark?.Observaciones)
            ? Pending
            : mark?.Observaciones?.Trim();

    public static string Version(int id, AsistenciaClase? row) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(
            new { Id = id, Exists = row is not null, Attendance = row?.Asistencia, Observation = row?.Observaciones, User = row?.Usuario, UpdatedTicks = row?.Fecha?.Ticks })));
}
