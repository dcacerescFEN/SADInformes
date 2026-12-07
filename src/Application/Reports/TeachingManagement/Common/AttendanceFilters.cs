using System.Globalization;

namespace Application.Reports.TeachingManagement.Common;

internal static class AttendanceFilters
{
    private static readonly DateOnly MinimumSqlDate = new(1753, 1, 1);

    public static (string From, string To) LegacyDateRange(string? start, string? end)
    {
        if (!DateOnly.TryParseExact(start, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var from)
            || !DateOnly.TryParseExact(end, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var to)
            || from < MinimumSqlDate || to < from)
        {
            throw new ArgumentException("Selecciona un rango de fechas válido.");
        }

        return (from.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
            to.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture));
    }

    public static string School(string? value)
    {
        var school = string.IsNullOrWhiteSpace(value) ? "0" : value.Trim();
        return school is "0" or "1" or "2" or "3"
            ? school
            : throw new ArgumentException("La escuela seleccionada no es válida.");
    }
}
