namespace Application.Reports.Accreditation.AuthorPublications.Queries.GetAuthorPublications;

public sealed record AuthorPublicationMetricDTO(long Count, decimal Weighted);
public sealed record AuthorPublicationRowDTO(string? PersonCode, string? Name, IReadOnlyList<AuthorPublicationMetricDTO> Values);
public sealed record AuthorPublicationsDTO(
    IReadOnlyList<string> Metrics, IReadOnlyList<AuthorPublicationRowDTO> Rows, IReadOnlyList<AuthorPublicationMetricDTO> Totals);
