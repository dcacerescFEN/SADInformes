namespace Application.Reports.Accreditation.PublicationMaster.Common;

public interface IPublicationDocuments
{
    // A missing set means document availability could not be checked.
    IReadOnlySet<string>? ListFileNames(CancellationToken cancellationToken);
    Stream? OpenPdf(int publicationId, CancellationToken cancellationToken);
}
