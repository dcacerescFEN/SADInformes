using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Accreditation.PublicationMaster.Common;
using Domain.Common;

namespace Application.Reports.Accreditation.PublicationMaster.Queries.GetPublicationMaster;

public sealed record GetPublicationMaster : IRequest<ApiResponse<PublicationMasterDTO>>;

public sealed class GetPublicationMasterHandler(
    ISadContextProcedures procedures, IPublicationDocuments documents, IApiResponseService responses)
    : IRequestHandler<GetPublicationMaster, ApiResponse<PublicationMasterDTO>>
{
    public async Task<ApiResponse<PublicationMasterDTO>> Handle(
        GetPublicationMaster request, CancellationToken cancellationToken)
    {
        var records = await procedures.SpRec_PublicacionesAsync(cancellationToken: cancellationToken) ?? [];
        var accepted = records.Any(row => PublicationDocumentRules.IsAccepted(row.EstadoEnvio));
        var files = accepted ? documents.ListFileNames(cancellationToken) : null;
        var rows = records.Select(row => new PublicationMasterRowDTO(
            row.Id_Publicacion, row.Titulo, row.Journal, row.Año?.Trim(), row.Autores,
            row.Detalle, row.Pic, row.Stics, row.Forthcoming,
            PublicationDocumentRules.IsAccepted(row.EstadoEnvio)
                ? files?.Contains(PublicationDocumentRules.FileName(row.Id_Publicacion))
                : false)).ToArray();

        return responses.Success(new PublicationMasterDTO(rows, !accepted || files is not null));
    }
}
