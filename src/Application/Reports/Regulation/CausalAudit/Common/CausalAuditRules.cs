namespace Application.Reports.Regulation.CausalAudit.Common;

/// <summary>
/// Opciones y validación de los filtros de la auditoría causal de eliminación,
/// migradas desde <c>AplicacionReglamento/AuditoriaCausalEliminacion.aspx</c>.
/// </summary>
internal static class CausalAuditRules
{
    private static readonly (string Value, string Text)[] CareerCatalog =
    [
        ("", "Todas"),
        ("IC", "Ingenieria Comercial"),
        ("IICG", "Ingenieria en Informacion y Control de Gestion"),
        ("CA", "Contador Auditor"),
    ];

    private static readonly (string Value, string Text)[] StateCatalog =
    [
        ("", "Todos"),
        ("COINCIDE", "Coincide"),
        ("SOLO_SITUACION", "Solo situacion academica"),
        ("SOLO_CAUSAL", "Solo causal confirmada"),
    ];

    public static IReadOnlyList<(string Value, string Text)> Careers => CareerCatalog;

    public static IReadOnlyList<(string Value, string Text)> States => StateCatalog;

    public static string Period(string? value)
    {
        var period = value?.Trim() ?? "";
        return period.Length <= 10
            ? period
            : throw new ArgumentException("El período no es válido.");
    }

    public static string Career(string? value) =>
        Normalize(value, CareerCatalog, "La carrera no es válida.");

    public static string State(string? value) =>
        Normalize(value, StateCatalog, "El estado de auditoría no es válido.");

    private static string Normalize(
        string? value, (string Value, string Text)[] catalog, string message)
    {
        var normalized = value?.Trim().ToUpperInvariant() ?? "";
        return normalized.Length == 0 || catalog.Any(entry => entry.Value == normalized)
            ? normalized
            : throw new ArgumentException(message);
    }
}
