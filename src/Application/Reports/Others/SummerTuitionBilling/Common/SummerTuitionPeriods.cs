using System.Globalization;
using Application.Common.Interfaces;

namespace Application.Reports.Others.SummerTuitionBilling.Common;

internal static class SummerTuitionPeriods
{
    public static async Task<(string Code, string Label)[]> LoadAsync(ISadContextProcedures procedures, CancellationToken ct)
    {
        var earliest = (DateTime.Today.Year - 2).ToString(CultureInfo.InvariantCulture) + "0";
        var rows = await procedures.SpRec_PeriodosAcademicosIntegralAsync(
            earliest, "SEMESTRAL", "SI", 0, "NO", cancellationToken: ct) ?? [];
        return rows.Where(row => !string.IsNullOrWhiteSpace(row.Periodo))
            .Select(row => (Code: row.Periodo!.Trim(), Label: row.PeriodoLargo?.Trim()))
            .Where(row => row.Code.Length <= 5)
            .DistinctBy(row => row.Code, StringComparer.Ordinal)
            .OrderByDescending(row => row.Code, StringComparer.Ordinal)
            .Select(row => (row.Code, string.IsNullOrEmpty(row.Label) ? row.Code : row.Label))
            .ToArray();
    }
}
