using Application.Common.Interfaces;
using Domain.Entities.Sad.Sp;

namespace Application.Reports.Others.SelectiveStudentLists.Common;

internal static class SelectiveStudentListCatalogues
{
    public static readonly IReadOnlyList<(string Value, string Text)> Majors =
    [
        ("Todas", "Todas"), ("PC", "Plan Común"), ("MA", "Mención Administración"), ("ME", "Mención Economía"),
    ];

    public static bool ShowsMajor(string studentType) =>
        studentType.Equals("IC", StringComparison.OrdinalIgnoreCase)
        || studentType.Equals("Todos", StringComparison.OrdinalIgnoreCase);

    public static bool HasCode(string? value, int maxLength) =>
        !string.IsNullOrWhiteSpace(value) && value.Length <= maxLength && !value.Any(char.IsControl);

    public static async Task<List<SpRecTiposAlumnoResult>> GetTypes(ISadContextProcedures procedures, CancellationToken ct) =>
        await procedures.SpRec_TiposAlumnoAsync("SI", "", cancellationToken: ct) ?? [];

    public static async Task<List<SpRecPeriodosAcademicosResult>> GetPeriods(ISadContextProcedures procedures, CancellationToken ct) =>
        await procedures.SpRec_PeriodosAcademicosAsync("1900", 0, "SI", "%", cancellationToken: ct) ?? [];

    public static async Task<List<SpRecSituacionesAcademicasXTipoAlumnoResult>> GetSituations(
        ISadContextProcedures procedures, string studentType, CancellationToken ct) =>
        await procedures.SpRec_SituacionesAcademicasXTipoAlumnoAsync(studentType, "SI", cancellationToken: ct) ?? [];
}
