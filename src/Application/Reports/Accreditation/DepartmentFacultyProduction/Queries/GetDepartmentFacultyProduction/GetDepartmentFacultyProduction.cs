using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Accreditation.Common;
using Application.Reports.Accreditation.DepartmentFacultyProduction.Common;
using Domain.Common;
using Domain.Entities.Sad.Sp;

namespace Application.Reports.Accreditation.DepartmentFacultyProduction.Queries.GetDepartmentFacultyProduction;

public sealed record GetDepartmentFacultyProduction(string? From, string? To, string? Department)
    : IRequest<ApiResponse<DepartmentFacultyProductionDTO>>;

public sealed class GetDepartmentFacultyProductionHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetDepartmentFacultyProduction, ApiResponse<DepartmentFacultyProductionDTO>>
{
    private static readonly (string Label, Func<SpRecDepartmentFacultyProductionResult, long> Value)[] Metrics =
    [
        ("PRJ ISI", row => row.PrjIsi),
        ("PRJ Nacional", row => row.PrjNational),
        ("PRJ Internacional no ISI", row => row.PrjInternational),
        ("Total PRJS", PrjTotal),
        ("Libro", row => row.Book),
        ("Capítulo de Libro", row => row.BookChapter),
        ("Research Monographs", row => row.ResearchMonographs),
        ("Peer Reviewed Proceedings", row => row.PeerReviewedProceedings),
        ("Peer Reviewed Paper Presentations", row => row.PeerReviewedPaperPresentations),
        ("Non Peer Reviewed Journals", row => row.NonPeerReviewedJournals),
        ("Faculty Research Seminar", row => row.FacultyResearchSeminar),
        ("Revista Profesional con comité editorial", row => row.EditorialJournal),
        ("Caso", row => row.Case),
        ("Columna de Opinión", row => row.OpinionColumn),
        ("Others", row => row.Others),
        ("Total PIC", PicTotal),
        ("Learning Pedagogical Research", row => row.LearningPedagogicalResearch),
        ("Contributions Practice", row => row.ContributionsPractice),
        ("Discipline Based Research", row => row.DisciplineBasedResearch),
        ("Total STICS", SticsTotal),
    ];

    public async Task<ApiResponse<DepartmentFacultyProductionDTO>> Handle(
        GetDepartmentFacultyProduction request, CancellationToken cancellationToken)
    {
        var department = FacultyProductionDepartments.Options
            .FirstOrDefault(option => option.Value == request.Department).Value
            ?? throw new ArgumentException("Seleccione un departamento válido.");
        var (from, to) = await AccreditationYears.ValidateRange(procedures, request.From, request.To, cancellationToken);
        var result = await procedures.SpRec_AcreditacionResumenXDepartamentoAsync(
            from, to, department, cancellationToken: cancellationToken) ?? [];

        var rows = result.Select(row => new DepartmentFacultyProductionRowDTO(
            row.Año?.Trim() ?? "", Metrics.Select(metric => metric.Value(row)).ToArray())).ToArray();
        var totals = Enumerable.Range(0, Metrics.Length).Select(index => rows.Sum(row => row.Values[index])).ToArray();
        return responses.Success(new DepartmentFacultyProductionDTO(Metrics.Select(metric => metric.Label).ToArray(), rows, totals));
    }

    private static long PrjTotal(SpRecDepartmentFacultyProductionResult row) =>
        (long)row.PrjIsi + row.PrjNational + row.PrjInternational;

    private static long PicTotal(SpRecDepartmentFacultyProductionResult row) =>
        PrjTotal(row) + row.Book + row.BookChapter + row.ResearchMonographs + row.PeerReviewedProceedings
        + row.PeerReviewedPaperPresentations + row.NonPeerReviewedJournals + row.FacultyResearchSeminar
        + row.EditorialJournal + row.Case + row.OpinionColumn + row.Others;

    private static long SticsTotal(SpRecDepartmentFacultyProductionResult row) =>
        (long)row.LearningPedagogicalResearch + row.ContributionsPractice + row.DisciplineBasedResearch;
}
