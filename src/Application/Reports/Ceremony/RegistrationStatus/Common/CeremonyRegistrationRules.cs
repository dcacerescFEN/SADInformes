namespace Application.Reports.Ceremony.RegistrationStatus.Common;

internal static class CeremonyRegistrationRules
{
    public static readonly (string Value, string Text, string Type, string Mention, string? MentionFilter)[]
        Careers =
        [
            ("IC|MA", "IC - MA", "IC", "NA", "MA"),
            ("IC|ME", "IC - ME", "IC", "NA", "ME"),
            ("IICG|NA", "IICG", "IICG", "NA", null),
            ("CA|NA", "CA", "CA", "NA", null),
        ];

    public static readonly string[] States =
        ["TODOS", "PENDIENTE", "PRE CONFIRMADO", "CONFIRMADO", "POSPUESTO",
            "RENUNCIADO", "NO CONFIRMADO", "SIN RESPUESTA"];

    public static string Period(string? value) =>
        value?.Trim() is { Length: > 0 and <= 5 } period
            ? period
            : throw new ArgumentException("El período no es válido.");

    public static string State(string? value)
    {
        var state = value?.Trim().ToUpperInvariant() ?? "TODOS";
        return States.Contains(state) ? state : throw new ArgumentException("El estado no es válido.");
    }

    public static IReadOnlyList<(string Value, string Type, string Mention, string? MentionFilter)> CareerFilters(
        string? value)
    {
        var selected = (value ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var result = new List<(string, string, string, string?)>();
        foreach (var item in selected)
        {
            var career = Careers.FirstOrDefault(option => option.Value == item);
            if (career.Value is null) throw new ArgumentException("La carrera no es válida.");
            result.Add((career.Value, career.Type, career.Mention, career.MentionFilter));
        }
        return result.Count == 0
            ? throw new ArgumentException("Seleccione al menos una carrera para consultar.")
            : result;
    }

    public static string ViewState(string? state, string? period)
    {
        var current = (state ?? "").Trim().ToUpperInvariant();
        if (current == "PENDIENTE" && period is { Length: >= 4 }
            && int.TryParse(period[..4], out var year) && year < DateTime.Now.Year)
            return "SIN RESPUESTA";
        return current;
    }
}
