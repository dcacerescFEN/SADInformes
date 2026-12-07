using Application.Common.Interfaces;
using Domain.Entities.Sad.Sp;

namespace Application.Reports.Others.GraduateSurveyTeachers.Common;

internal static class GraduateSurveyTeacherCatalogue
{
    public static readonly IReadOnlyList<(string Value, string Text)> Careers =
    [
        ("IC", "Ingeniería Comercial"),
        ("IICG", "Ingeniería en Información y Control de Gestión"),
    ];

    public static async Task<List<SpRecGraduateSurveyPeriodResult>> Periods(
        ISadContextProcedures procedures, CancellationToken cancellationToken)
    {
        var rows = await procedures.SpRec_EncuestaEgresadosProfesoresPeriodosAsync(cancellationToken: cancellationToken) ?? [];
        return rows.Where(row => IsPeriod(row.Periodo)).ToList();
    }

    public static bool IsPeriod(string? value) =>
        value is { Length: 5 } && value.All(char.IsAsciiLetterOrDigit);
}
