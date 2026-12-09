using Application.Common.Interfaces;

namespace Application.Reports.Others.SportsTeamStudents.Common;

internal static class SportsTeamStudentFilters
{
    public const string AllPeriods = "TODOS";
    public const string AllTeams = "TODAS";

    public static string Value(string? input, string all, string error)
    {
        var value = input?.Trim();
        if (string.IsNullOrEmpty(value) || value.Length > 50)
            throw new ArgumentException(error);
        return string.Equals(value, all, StringComparison.OrdinalIgnoreCase) ? all : value;
    }

    public static async Task<string[]> Periods(ISadContextProcedures procedures, CancellationToken ct)
    {
        var rows = await procedures.SpRec_SeleccionesDeportivasPeriodosAsync(cancellationToken: ct);
        return Options(rows.Select(row => row.Periodo), AllPeriods);
    }

    public static async Task<string[]> Teams(ISadContextProcedures procedures, CancellationToken ct)
    {
        var rows = await procedures.SpRec_SeleccionesDeportivasAsync(cancellationToken: ct);
        return Options(rows.Select(row => row.Organismo), AllTeams);
    }

    private static string[] Options(IEnumerable<string?> values, string all) =>
        values.Select(value => value?.Trim()).OfType<string>()
            .Where(value => value.Length > 0)
            .Prepend(all).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
}
