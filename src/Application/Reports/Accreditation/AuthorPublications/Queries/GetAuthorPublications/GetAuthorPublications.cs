using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Accreditation.Common;
using Domain.Common;
using Domain.Entities.Sad.Sp;

namespace Application.Reports.Accreditation.AuthorPublications.Queries.GetAuthorPublications;

public sealed record GetAuthorPublications(string? From, string? To) : IRequest<ApiResponse<AuthorPublicationsDTO>>;

public sealed class GetAuthorPublicationsHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetAuthorPublications, ApiResponse<AuthorPublicationsDTO>>
{
    private static readonly (string Label, Func<SpRecAuthorPublicationsResult, AuthorPublicationMetricDTO> Value)[] Metrics =
    [
        ("Prj", Prj),
        ("OCI", Oci),
        ("Total", row =>
        {
            var prj = Prj(row);
            var oci = Oci(row);
            return new(prj.Count + oci.Count, prj.Weighted + oci.Weighted);
        }),
        ("Prj Isi", row => new(row.PrjIsi, row.PrjIsiWeighted)),
        ("PRJ INTERNACIONAL NO ISI", row => new(row.PrjInternational, row.PrjInternationalWeighted)),
        ("PRJ NACIONAL", row => new(row.PrjNational, row.PrjNationalWeighted)),
        ("Research Monographs", row => new(row.ResearchMonographs, row.ResearchMonographsWeighted)),
        ("Libro", row => new(row.Book, row.BookWeighted)),
        ("Capítulo de Libro", row => new(row.BookChapter, row.BookChapterWeighted)),
        ("Peer Reviewed Proceedings", row => new(row.PeerReviewedProceedings, row.PeerReviewedProceedingsWeighted)),
        ("Peer Reviewed Paper Presentations", row => new(row.PeerReviewedPaperPresentations, row.PeerReviewedPaperPresentationsWeighted)),
        ("Faculty Research Seminar", row => new(row.FacultyResearchSeminar, row.FacultyResearchSeminarWeighted)),
        ("Non Peer Reviewed Journals", row => new(row.NonPeerReviewedJournals, row.NonPeerReviewedJournalsWeighted)),
        ("Others", row => new(row.Others, row.OthersWeighted)),
        ("Learning Pedagogical Research", row => new(row.LearningPedagogicalResearch, row.LearningPedagogicalResearchWeighted)),
        ("Contributions Practice", row => new(row.ContributionsPractice, row.ContributionsPracticeWeighted)),
        ("Discipline Based Research", row => new(row.DisciplineBasedResearch, row.DisciplineBasedResearchWeighted)),
        ("Sin Datos", row => new(row.NoData, row.NoDataWeighted)),
    ];

    public async Task<ApiResponse<AuthorPublicationsDTO>> Handle(
        GetAuthorPublications request, CancellationToken cancellationToken)
    {
        var (from, to) = await AccreditationYears.ValidateRange(procedures, request.From, request.To, cancellationToken);
        var result = await procedures.SpRec_AcreditacionResumenPublicacionesXAutorAsync(
            from, to, "%", cancellationToken: cancellationToken) ?? [];

        var rows = result.Select(row => new AuthorPublicationRowDTO(
            row.PersonCode?.Trim(), row.Nombre, Metrics.Select(metric => metric.Value(row)).ToArray())).ToArray();
        var totals = Enumerable.Range(0, Metrics.Length).Select(index => new AuthorPublicationMetricDTO(
            rows.Sum(row => row.Values[index].Count), rows.Sum(row => row.Values[index].Weighted))).ToArray();
        return responses.Success(new AuthorPublicationsDTO(Metrics.Select(metric => metric.Label).ToArray(), rows, totals));
    }

    private static AuthorPublicationMetricDTO Prj(SpRecAuthorPublicationsResult row) =>
        new((long)row.PrjIsi + row.PrjInternational + row.PrjNational,
            row.PrjIsiWeighted + row.PrjInternationalWeighted + row.PrjNationalWeighted);

    // This is the set of categories used by the original report for OCI.
    private static AuthorPublicationMetricDTO Oci(SpRecAuthorPublicationsResult row) =>
        new((long)row.ResearchMonographs + row.Book + row.BookChapter + row.PeerReviewedProceedings + row.PeerReviewedPaperPresentations
                + row.FacultyResearchSeminar + row.NonPeerReviewedJournals + row.NoData,
            row.ResearchMonographsWeighted + row.BookWeighted + row.BookChapterWeighted + row.PeerReviewedProceedingsWeighted
                + row.PeerReviewedPaperPresentationsWeighted + row.FacultyResearchSeminarWeighted
                + row.NonPeerReviewedJournalsWeighted + row.NoDataWeighted);
}
