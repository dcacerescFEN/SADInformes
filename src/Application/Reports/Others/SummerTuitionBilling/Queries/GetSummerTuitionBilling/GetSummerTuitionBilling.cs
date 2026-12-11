using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.SummerTuitionBilling.Common;
using Domain.Common;

namespace Application.Reports.Others.SummerTuitionBilling.Queries.GetSummerTuitionBilling;

public sealed record GetSummerTuitionBilling(string? Period) : IRequest<ApiResponse<SummerTuitionBillingDTO>>;

public sealed class GetSummerTuitionBillingHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetSummerTuitionBilling, ApiResponse<SummerTuitionBillingDTO>>
{
    public async Task<ApiResponse<SummerTuitionBillingDTO>> Handle(GetSummerTuitionBilling request, CancellationToken ct)
    {
        var period = request.Period?.Trim();
        if (period is null || period.Length is < 1 or > 5 ||
            !(await SummerTuitionPeriods.LoadAsync(procedures, ct)).Any(option => option.Code == period))
            throw new ArgumentException("Seleccione un período de verano válido.");

        var results = await procedures.SpRec_FacturacionArancelVeranoAsync(period, cancellationToken: ct);
        var rows = results.Select(row => new SummerTuitionBillingRowDTO(
            row.Rut, row.Nombre, row.SegundoNombre, row.ApellidoP, row.ApellidoM, row.Calle,
            row.Numero, row.Pais, row.Comuna, row.Ciudad, row.CentroCostos, row.Monto, row.Glosa,
            row.MedioPago, row.CodAutorizacion, row.MontoTransferencia, row.Fecha)).ToArray();
        return responses.Success(new SummerTuitionBillingDTO(period, rows));
    }
}
