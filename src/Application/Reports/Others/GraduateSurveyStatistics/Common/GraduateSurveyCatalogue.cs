using Application.Common.Interfaces;
using Domain.Entities.Sad.Sp;

namespace Application.Reports.Others.GraduateSurveyStatistics.Common;

internal static class GraduateSurveyCatalogue
{
    internal sealed record Section(string Key, string Name, string Group, GraduateSurveyRating? Rating = null);

    public static readonly IReadOnlyList<string> Careers = ["IC", "IICG", "CA"];

    public static readonly IReadOnlyList<Section> Sections =
    [
        new("teaching-ability", "Capacidad Pedagógica", "Profesores", GraduateSurveyRating.TeachingAbility),
        new("academic-qualifications", "Calificación Académica", "Profesores", GraduateSurveyRating.AcademicQualifications),
        new("part-time", "Profesores PART-TIME", "Profesores", GraduateSurveyRating.PartTimeTeachers),
        new("dissatisfaction", "Insatisfacción", "Profesores"),
        new("theory", "Conocimientos Teóricos", "Mejores Profesores"),
        new("practice", "Experiencia Práctico Profesional", "Mejores Profesores"),
        new("teacher-development", "Capacidad Formativo-Pedagógica", "Mejores Profesores"),
        new("assistants", "Ayudantes", "Plan de estudios"),
        new("add-to-plan", "Agregar al Plan de Estudios", "Plan de estudios"),
        new("remove-from-plan", "Quitar del Plan de Estudios", "Plan de estudios"),
        new("faculty", "Facultad", "Servicios de Apoyo", GraduateSurveyRating.Faculty),
        new("infrastructure", "Infraestructura", "Servicios de Apoyo", GraduateSurveyRating.Infrastructure),
        new("education", "Formación", "Preguntas Generales", GraduateSurveyRating.Education),
        new("tools", "Herramientas", "Preguntas Generales", GraduateSurveyRating.Tools),
        new("communications", "Comunicaciones", "Preguntas Generales"),
        new("comparisons", "Comparaciones", "Preguntas Generales", GraduateSurveyRating.Comparisons),
        new("final-comment", "Comentario Final", "Comentarios"),
    ];

    public static async Task<List<SpRecGraduateSurveyPeriodResult>> Periods(
        ISadContextProcedures procedures, CancellationToken cancellationToken)
    {
        var periods = await procedures.SpRec_EncuestaEgresados_PeriodosAsync(cancellationToken: cancellationToken) ?? [];
        return periods.Where(row => IsPeriod(row.Periodo)).ToList();
    }

    public static async Task<(string Period, string Career)> Validate(
        ISadContextProcedures procedures, string? period, string? career, CancellationToken cancellationToken)
    {
        if (career is null || !Careers.Contains(career))
            throw new ArgumentException("La carrera no es válida.");
        if (!IsPeriod(period) || !(await Periods(procedures, cancellationToken)).Any(row => row.Periodo == period))
            throw new ArgumentException("El período no es válido.");
        return (period!, career);
    }

    // The legacy procedures build their own SQL using these values.
    private static bool IsPeriod(string? period) =>
        period is { Length: 5 } && period.All(char.IsAsciiLetterOrDigit);
}
