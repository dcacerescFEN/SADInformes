using Application.Common.Interfaces;

namespace Application.Reports.See.PartTimeProfessors.Common;

internal static class PartTimeProfessorPeriods
{
    public static async Task<(string Code, string Label)[]> LoadAsync(ISadContextProcedures procedures, CancellationToken ct)
    {
        var rows = await procedures.SpRec_PeriodosAcademicosXTipoAsync(
            "PERÍODO", "PREGRADO", "19000", cancellationToken: ct) ?? [];
        return rows.Where(row => !string.IsNullOrWhiteSpace(row.Periodo))
            .Select(row => (Code: row.Periodo!.Trim(), Label: row.PeriodoLargo?.Trim()))
            .Where(row => row.Code.Length <= 5)
            .DistinctBy(row => row.Code, StringComparer.Ordinal)
            .OrderByDescending(row => row.Code, StringComparer.Ordinal)
            .Select(row => (row.Code, string.IsNullOrEmpty(row.Label) ? row.Code : row.Label))
            .ToArray();
    }
}
