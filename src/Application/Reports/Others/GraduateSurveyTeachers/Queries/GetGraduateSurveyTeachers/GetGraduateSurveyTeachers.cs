using System.Globalization;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.GraduateSurveyTeachers.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Others.GraduateSurveyTeachers.Queries.GetGraduateSurveyTeachers;

public sealed record GetGraduateSurveyTeachers(string? Career, string? From, string? To)
    : IRequest<ApiResponse<GraduateSurveyTeachersDTO>>;

public sealed class GetGraduateSurveyTeachersHandler(
    ISadContext context, ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetGraduateSurveyTeachers, ApiResponse<GraduateSurveyTeachersDTO>>
{
    private const string PersonCollation = "Modern_Spanish_CI_AI";
    private static readonly StringComparer PersonCodes = StringComparer.Create(
        CultureInfo.GetCultureInfo("es-ES"), CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace);
    private static readonly (string Key, string Name, string Prefix, int Slot)[] Categories =
    [
        ("theory", "Conocimientos Teóricos", "Conoc.", 1),
        ("practice", "Experiencia Práctico Profesional", "Exper.", 2),
        ("teaching", "Capacidad Formativo Pedagógica", "Pedag.", 3),
    ];

    public async Task<ApiResponse<GraduateSurveyTeachersDTO>> Handle(
        GetGraduateSurveyTeachers request, CancellationToken cancellationToken)
    {
        var (career, start, end) = await Validate(request, cancellationToken);
        var sample = await procedures.SpRec_EncuestaEgresadosProfesoresMuestraAsync(
            career, start, end, cancellationToken: cancellationToken) ?? [];
        var sampleRows = sample.Select(row => new GraduateSurveyTeacherSampleRowDTO(
            row.Periodo, row.Muestra ?? 0, row.Contestadas ?? 0)).ToArray();

        var survey = await (
            from answer in context.EncuestaEgresados.AsNoTracking()
            join student in context.Alumnos on answer.CodAlumno equals student.CodAlumno
            where student.TipoAlumno == career && string.Compare(answer.Periodo, start) >= 0
                && string.Compare(answer.Periodo, end) <= 0
            select new
            {
                answer.Periodo,
                answer.P5A1, answer.P5B1, answer.P5C1,
                answer.P5A2, answer.P5B2, answer.P5C2,
                answer.P5A3, answer.P5B3, answer.P5C3,
            }).ToListAsync(cancellationToken);

        // SAD counts every occurrence across A, B and C for the selected numeric slot.
        var nominations = survey.SelectMany(answer => new[]
            {
                new Nomination(answer.Periodo, 1, answer.P5A1),
                new Nomination(answer.Periodo, 1, answer.P5B1),
                new Nomination(answer.Periodo, 1, answer.P5C1),
                new Nomination(answer.Periodo, 2, answer.P5A2),
                new Nomination(answer.Periodo, 2, answer.P5B2),
                new Nomination(answer.Periodo, 2, answer.P5C2),
                new Nomination(answer.Periodo, 3, answer.P5A3),
                new Nomination(answer.Periodo, 3, answer.P5B3),
                new Nomination(answer.Periodo, 3, answer.P5C3),
            })
            .Select(item => item with { Teacher = item.Teacher?.TrimEnd(' ') })
            .Where(item => !string.IsNullOrEmpty(item.Teacher))
            .ToArray();

        var codes = nominations.Select(item => item.Teacher!).Distinct(PersonCodes).ToArray();
        var people = codes.Length == 0 ? [] : await context.Personas.AsNoTracking()
            .Where(person => codes.Contains(EF.Functions.Collate(person.CodPersona, PersonCollation)))
            .Select(person => new Teacher(person.CodPersona, person.Apellido1 + (person.Apellido2 == null ? "" : " " + person.Apellido2)
                + " " + person.Nombre1))
            .ToListAsync(cancellationToken);
        var rankings = Categories.Select(category => Ranking(
            category.Key, category.Name, nominations.Where(item => item.Slot == category.Slot), people, category.Slot))
            .Append(Ranking("total", "Acumulado", nominations, people, null)).ToArray();

        return responses.Success(new GraduateSurveyTeachersDTO(
            new GraduateSurveyTeacherSampleDTO(sampleRows, new GraduateSurveyTeacherTotalsDTO(
                sampleRows.Sum(row => row.Sample), sampleRows.Sum(row => row.Completed))),
            rankings));
    }

    private async Task<(string Career, string From, string To)> Validate(
        GetGraduateSurveyTeachers request, CancellationToken cancellationToken)
    {
        if (!GraduateSurveyTeacherCatalogue.Careers.Any(career => career.Value == request.Career))
            throw new ArgumentException("La carrera no es válida.");
        if (!GraduateSurveyTeacherCatalogue.IsPeriod(request.From) || !GraduateSurveyTeacherCatalogue.IsPeriod(request.To))
            throw new ArgumentException("Seleccione períodos válidos.");
        if (string.CompareOrdinal(request.From, request.To) > 0)
            throw new ArgumentException("El período Desde debe ser anterior o igual al período Hasta.");

        var periods = await GraduateSurveyTeacherCatalogue.Periods(procedures, cancellationToken);
        if (!periods.Any(row => row.Periodo == request.From) || !periods.Any(row => row.Periodo == request.To))
            throw new ArgumentException("Seleccione períodos válidos.");
        return (request.Career!, request.From!, request.To!);
    }

    private static GraduateSurveyTeacherRankingDTO Ranking(
        string key, string name, IEnumerable<Nomination> nominations, IReadOnlyList<Teacher> people, int? slot)
    {
        var nominees = nominations.ToLookup(item => item.Teacher!, PersonCodes);
        var periods = nominees.SelectMany(group => group).Select(item => item.Period).Distinct().Order(StringComparer.Ordinal);
        var columns = slot is { } position
            ? periods.Select(period => (Label: period, Period: period, Slot: position)).ToArray()
            : periods.SelectMany(period => Categories.Select(category =>
                (Label: category.Prefix + " " + period, Period: period, category.Slot))).ToArray();

        var rows = people.Where(person => nominees.Contains(person.Code.TrimEnd(' ')))
            .Select(person =>
            {
                var totals = nominees[person.Code.TrimEnd(' ')].ToLookup(item => (item.Period, item.Slot));
                var counts = columns.Select(column => totals[(column.Period, column.Slot)].Count()).ToArray();
                return new GraduateSurveyTeacherRowDTO(person.Name.Replace("'", "''"), counts, counts.Sum());
            })
            .OrderByDescending(row => row.Total).ThenBy(row => row.Name, StringComparer.Ordinal).ToArray();
        return new GraduateSurveyTeacherRankingDTO(key, name, columns.Select(column => column.Label).ToArray(), rows);
    }

    private sealed record Nomination(string Period, int Slot, string? Teacher);
    private sealed record Teacher(string Code, string Name);
}
