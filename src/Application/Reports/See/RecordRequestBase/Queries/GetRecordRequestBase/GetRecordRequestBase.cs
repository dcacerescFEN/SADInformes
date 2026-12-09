using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.See.RecordRequestBase.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.See.RecordRequestBase.Queries.GetRecordRequestBase;

public sealed record GetRecordRequestBase(string? Period) : IRequest<ApiResponse<RecordRequestBaseDTO>>;

public sealed class GetRecordRequestBaseHandler(
    ISadContext context, ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetRecordRequestBase, ApiResponse<RecordRequestBaseDTO>>
{
    public async Task<ApiResponse<RecordRequestBaseDTO>> Handle(GetRecordRequestBase request, CancellationToken ct)
    {
        if (request.Period?.Trim() is not { Length: 5 } period
            || !await RecordRequestBasePeriods.Eligible(context).AnyAsync(row => row.Periodo == period, ct))
            throw new ArgumentException("Seleccione un período de pregrado válido.");

        var results = await procedures.SpRec_Informe_SEE_ListadoBaseActasAsync(period, cancellationToken: ct);
        var rows = results.Select(row => new RecordRequestBaseRowDTO(
            row.Periodo, row.Nom_Catedra, row.Cod_Catedra, row.Cod_Seccion, row.FechaExamen,
            row.FechaExamenManual, row.FechaTope, row.Cantidad, row.Pendientes, row.Nombre,
            row.CorreoFen, row.CorreoPersonal)).ToArray();
        return responses.Success(new RecordRequestBaseDTO(rows));
    }
}
