using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Accreditation.PublicationMaster.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Accreditation.PublicationMaster.Queries.GetPublicationDocument;

public sealed record GetPublicationDocument(int Id) : IRequest<Stream?>;

public sealed class GetPublicationDocumentHandler(ISadContext context, IPublicationDocuments documents)
    : IRequestHandler<GetPublicationDocument, Stream?>
{
    public async Task<Stream?> Handle(GetPublicationDocument request, CancellationToken cancellationToken)
    {
        if (request.Id <= 0)
            return null;

        var status = await context.PublicationDetails.AsNoTracking()
            .Where(publication => publication.Id == request.Id)
            .Select(publication => publication.SubmissionStatus)
            .SingleOrDefaultAsync(cancellationToken);

        return PublicationDocumentRules.IsAccepted(status) ? documents.OpenPdf(request.Id, cancellationToken) : null;
    }
}
