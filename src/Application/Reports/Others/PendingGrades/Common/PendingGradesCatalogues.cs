using Application.Common.Interfaces;
using Domain.Entities.Sad.Sp;

namespace Application.Reports.Others.PendingGrades.Common;

internal static class PendingGradesCatalogues
{
    public static async Task<List<SpRecPeriodosAcademicosResult>> GetPeriods(
        ISadContextProcedures procedures, CancellationToken cancellationToken)
    {
        // Defaults of the parameterless call in SAD.
        var rows = await procedures.SpRec_PeriodosAcademicosAsync(
            "20040", 0, "NO", "%", cancellationToken: cancellationToken) ?? [];
        return rows.Where(row => IsValidCode(row.Periodo, 5)).ToList();
    }

    public static async Task<List<SpRecEjecutivosResult>> GetExecutives(
        ISadContextProcedures procedures, CancellationToken cancellationToken)
    {
        var rows = await procedures.SpRec_EjecutivosAsync(1, cancellationToken: cancellationToken) ?? [];
        return rows.Where(row => IsValidCode(row.Usuario, 30)).ToList();
    }

    public static bool IsValidCode(string? code, int maxLength) =>
        !string.IsNullOrWhiteSpace(code) && code.Length <= maxLength && !code.Any(char.IsControl);
}
