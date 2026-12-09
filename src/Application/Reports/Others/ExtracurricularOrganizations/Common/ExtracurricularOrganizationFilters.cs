using Application.Common.Interfaces;

namespace Application.Reports.Others.ExtracurricularOrganizations.Common;

internal static class ExtracurricularOrganizationFilters
{
    public const string All = "TODOS";
    public const string ProjectType = "PROYECTO EXTRACURRICULAR";

    public static string Value(string? value, string error)
    {
        var text = value?.Trim();
        if (string.IsNullOrEmpty(text) || text.Length > 50)
            throw new ArgumentException(error);
        return string.Equals(text, All, StringComparison.OrdinalIgnoreCase) ? All : text;
    }

    public static async Task<string[]> Organizations(ISadContextProcedures procedures, CancellationToken ct)
    {
        var rows = await procedures.SpRec_OrganismosAsync(ProjectType, cancellationToken: ct);
        return Options(rows.Select(row => row.Organismo));
    }

    public static async Task<string[]> Periods(ISadContextProcedures procedures, string organization, CancellationToken ct)
    {
        if (organization == All)
            return [All];

        var rows = await procedures.SpRec_OrganismoPeriodosAsync(organization, cancellationToken: ct);
        return Options(rows.Select(row => row.Periodo));
    }

    private static string[] Options(IEnumerable<string?> values) =>
        values.Select(value => value?.Trim()).OfType<string>()
            .Where(value => value.Length > 0)
            .Prepend(All).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
}
