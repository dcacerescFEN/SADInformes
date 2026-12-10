using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.See.PendingRecords.Common;
using Domain.Common;

namespace Application.Reports.See.PendingRecords.Queries.GetPendingRecords;

public sealed record GetPendingRecords(string? Period) : IRequest<ApiResponse<PendingRecordsDTO>>;

public sealed class GetPendingRecordsHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetPendingRecords, ApiResponse<PendingRecordsDTO>>
{
    public async Task<ApiResponse<PendingRecordsDTO>> Handle(GetPendingRecords request, CancellationToken ct)
    {
        if (request.Period?.Trim() is not { Length: 5 } period
            || !(await PendingRecordPeriods.Load(procedures, ct)).Contains(period, StringComparer.Ordinal))
            throw new ArgumentException("Seleccione un período de pregrado válido.");

        var results = await procedures.SpRec_Informe_SEE_ListadoBaseActasPendientesAsync(period, cancellationToken: ct);
        var rows = results.Select(row => new PendingRecordRowDTO(
            row.Periodo, row.Cod_Catedra, row.Cod_Seccion, row.NombreCatedra,
            row.CantidadPendiente, row.CantidadNoPendiente)).ToArray();
        return responses.Success(new PendingRecordsDTO(rows));
    }
}
