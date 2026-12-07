using Domain.Entities.Sad.Sp;

namespace Application.Reports.TeachingManagement.TeachingLoad.Common;

internal static class TeachingLoadRanks
{
    internal sealed record Rank(string Value, string Text, string Category, string? Appointment);

    public static readonly IReadOnlyList<Rank> Options =
    [
        new("ordinary", "Toda la categoría ordinaria", "ORDINARIA", null),
        new("ordinary-full", "Profesor Titular", "ORDINARIA", "PROFESOR TITULAR"),
        new("ordinary-associate", "Profesor Asociado", "ORDINARIA", "PROFESOR ASOCIADO"),
        new("ordinary-assistant", "Profesor Asistente", "ORDINARIA", "PROFESOR ASISTENTE"),
        new("ordinary-aide", "Ayudante", "ORDINARIA", "AYUDANTE"),
        new("ordinary-instructor", "Instructor", "ORDINARIA", "INSTRUCTOR"),
        new("teaching", "Toda la categoría docente", "DOCENTE", null),
        new("teaching-full", "Profesor Titular Docente", "DOCENTE", "PROFESOR TITULAR DOCENTE"),
        new("teaching-associate", "Profesor Asociado Docente", "DOCENTE", "PROFESOR ASOCIADO DOCENTE"),
        new("teaching-assistant", "Profesor Asistente Docente", "DOCENTE", "PROFESOR ASISTENTE DOCENTE"),
        new("adjunct", "Toda la categoría adjunta", "ADJUNTA", null),
        new("adjunct-instructor", "Instructor Adjunto", "ADJUNTA", "INSTRUCTOR ADJUNTO"),
        new("adjunct-professor", "Profesor Adjunto", "ADJUNTA", "PROFESOR ADJUNTO"),
    ];

    private static readonly HashSet<string> RankedProfessors = new(StringComparer.OrdinalIgnoreCase)
    {
        "PROFESOR TITULAR", "PROFESOR ASOCIADO", "PROFESOR ASISTENTE",
        "PROFESOR TITULAR DOCENTE", "PROFESOR ASOCIADO DOCENTE", "PROFESOR ASISTENTE DOCENTE",
    };

    public static Rank[]? Parse(string? value)
    {
        if (value is null or "*") return null;
        var values = value.Split('|', StringSplitOptions.RemoveEmptyEntries).ToHashSet(StringComparer.Ordinal);
        var selected = Options.Where(rank => values.Contains(rank.Value)).ToArray();
        if (selected.Length != values.Count)
            throw new ArgumentException("La jerarquía seleccionada no es válida.");
        return selected;
    }

    public static bool Includes(SpRecDocentesCargasResult row, Rank[]? selection) =>
        selection is null || selection.Any(rank =>
            string.Equals(row.Categoria?.Trim(), rank.Category, StringComparison.OrdinalIgnoreCase)
            && (rank.Appointment is null || string.Equals(row.Nombramiento?.Trim(), rank.Appointment, StringComparison.OrdinalIgnoreCase)));

    public static bool IsRankedProfessor(string? appointment) => RankedProfessors.Contains(appointment?.Trim() ?? "");
}
