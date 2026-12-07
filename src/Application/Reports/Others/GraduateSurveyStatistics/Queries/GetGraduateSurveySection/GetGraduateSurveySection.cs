using System.Globalization;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.GraduateSurveyStatistics.Common;
using Domain.Common;
using Domain.Entities.Sad.Sp;

namespace Application.Reports.Others.GraduateSurveyStatistics.Queries.GetGraduateSurveySection;

public sealed record GetGraduateSurveySection(string? Section, string? Period, string? Career)
    : IRequest<ApiResponse<GraduateSurveySectionDTO>>;

public sealed class GetGraduateSurveySectionHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetGraduateSurveySection, ApiResponse<GraduateSurveySectionDTO>>
{
    private static readonly CultureInfo DisplayCulture = CultureInfo.GetCultureInfo("es-CL");
    private static readonly string[] Ratings = ["Pregunta", "Muy Malo", "Malo", "Regular", "Bueno", "Muy Bueno", "Promedio"];
    private static readonly string[] Plan = ["Primera Preferencia", "Segunda Preferencia", "Tercera Preferencia"];

    public async Task<ApiResponse<GraduateSurveySectionDTO>> Handle(
        GetGraduateSurveySection request, CancellationToken cancellationToken)
    {
        var section = GraduateSurveyCatalogue.Sections.FirstOrDefault(option => option.Key == request.Section)
            ?? throw new ArgumentException("La sección no es válida.");
        var (period, career) = await GraduateSurveyCatalogue.Validate(
            procedures, request.Period, request.Career, cancellationToken);

        IReadOnlyList<GraduateSurveyTableDTO> tables = section.Rating is { } rating
            ? [await Rating(rating)]
            : section.Key switch
            {
                "dissatisfaction" => [await Dissatisfaction()],
                "theory" => [await Ranking(GraduateSurveyRanking.Theory)],
                "practice" => [await Ranking(GraduateSurveyRanking.ProfessionalPractice)],
                "teacher-development" => [await Ranking(GraduateSurveyRanking.Teaching)],
                "assistants" =>
                [
                    await Rating(GraduateSurveyRating.TeachingAssistants),
                    await Rating(GraduateSurveyRating.EconomicsAssistants, "Mención Economía"),
                    await Rating(GraduateSurveyRating.AdministrationAssistants, "Mención Administración"),
                ],
                "add-to-plan" => [await StudyPlan(remove: false)],
                "remove-from-plan" => [await StudyPlan(remove: true)],
                "communications" => [await Communications()],
                "final-comment" => [await Comments()],
                _ => throw new InvalidOperationException("La sección no está configurada."),
            };

        return responses.Success(new GraduateSurveySectionDTO(tables));

        async Task<GraduateSurveyTableDTO> Rating(GraduateSurveyRating kind, string? title = null)
        {
            var rows = await procedures.ReadGraduateSurveyRatingsAsync(kind, period, career, cancellationToken: cancellationToken) ?? [];
            var headers = kind is GraduateSurveyRating.TeachingAbility or GraduateSurveyRating.AcademicQualifications
                or GraduateSurveyRating.PartTimeTeachers or GraduateSurveyRating.TeachingAssistants
                or GraduateSurveyRating.EconomicsAssistants or GraduateSurveyRating.AdministrationAssistants
                ? new[] { "Pregunta", "Muy Malo (1)", "Malo (2)", "Regular (3)", "Bueno (4)", "Muy Bueno (5)", "Promedio" }
                : Ratings;
            return Table(headers, rows, row =>
            [
                row.Pregunta, Percent(row.Alternativa1, row.Total), Percent(row.Alternativa2, row.Total),
                Percent(row.Alternativa3, row.Total), Percent(row.Alternativa4, row.Total),
                Percent(row.Alternativa5, row.Total), row.Promedio?.ToString("0.0", DisplayCulture),
            ], title);
        }

        async Task<GraduateSurveyTableDTO> Ranking(GraduateSurveyRanking kind)
        {
            var rows = await procedures.ReadGraduateSurveyRankingAsync(kind, period, career, cancellationToken: cancellationToken) ?? [];
            return Table(["Profesor", "Frecuencia"], rows, row => [row.Profesor, row.Frecuencia?.ToString(DisplayCulture)]);
        }

        async Task<GraduateSurveyTableDTO> Dissatisfaction()
        {
            var rows = await procedures.SpRec_EncuestaEgresadosEstadisticasPregunta4Async(period, career, cancellationToken: cancellationToken) ?? [];
            return Table(["Profesor", "Motivo"], rows, row => [row.Profesor, row.Motivo]);
        }

        async Task<GraduateSurveyTableDTO> StudyPlan(bool remove)
        {
            var rows = await procedures.ReadGraduateSurveyStudyPlanAsync(remove, period, career, cancellationToken: cancellationToken) ?? [];
            return Table(Plan, rows, row => [row.PrimeraPreferencia, row.SegundaPreferencia, row.TerceraPreferencia]);
        }

        async Task<GraduateSurveyTableDTO> Communications()
        {
            var rows = await procedures.SpRec_EncuestaEgresadosEstadisticasPregunta13Async(period, career, cancellationToken: cancellationToken) ?? [];
            return Table(["Autoridad", "Sí", "No", "Comentarios"], rows, row =>
            {
                var total = (row.Si ?? 0) + (row.No ?? 0);
                return [row.Autoridad, CountAndPercent(row.Si, total), CountAndPercent(row.No, total), CommentLines(row.Comentarios)];
            });
        }

        async Task<GraduateSurveyTableDTO> Comments()
        {
            var rows = await procedures.SpRec_EncuestaEgresadosEstadisticasPregunta18Async(period, career, cancellationToken: cancellationToken) ?? [];
            return Table(["Motivos"], rows, row => [row.Motivos]);
        }
    }

    private static GraduateSurveyTableDTO Table<T>(
        IReadOnlyList<string> columns, IEnumerable<T> rows, Func<T, IReadOnlyList<string?>> map, string? title = null) =>
        new(title, columns, rows.Select(map).ToArray());

    private static string Percent(int? count, int? total) =>
        ((count ?? 0) * 100m / (total is > 0 ? total.Value : 1)).ToString("0.0", DisplayCulture) + "%";

    private static string CountAndPercent(int? count, int total) =>
        $"{count ?? 0} ({Percent(count, total)})";

    private static string? CommentLines(string? comments) => comments?.Replace("<ul>", "").Replace("</ul>", "").Replace("<li>", "").Replace("</li>", "\n").TrimEnd('\n');
}
