using Application.Common.Interfaces;

namespace Application.Reports.Accreditation.Common;

internal static class AccreditationYears
{
    public static async Task<string[]> List(ISadContextProcedures procedures, CancellationToken cancellationToken)
    {
        var rows = await procedures.SpRec_AcreditacionAñosAsync(cancellationToken: cancellationToken) ?? [];
        return rows.Select(row => row.Año?.Trim()).OfType<string>().Where(IsYear).Distinct().ToArray();
    }

    public static async Task<(string From, string To)> ValidateRange(
        ISadContextProcedures procedures, string? from, string? to, CancellationToken cancellationToken)
    {
        if (!IsYear(from) || !IsYear(to))
            throw new ArgumentException("Seleccione años válidos.");
        if (string.CompareOrdinal(from, to) > 0)
            throw new ArgumentException("El año Desde debe ser anterior o igual al año Hasta.");

        var years = await List(procedures, cancellationToken);
        if (!years.Contains(from) || !years.Contains(to))
            throw new ArgumentException("Seleccione años del catálogo de Acreditación.");

        return (from!, to!);
    }

    private static bool IsYear(string? year) => year is { Length: 4 } && year.All(char.IsAsciiDigit);
}
