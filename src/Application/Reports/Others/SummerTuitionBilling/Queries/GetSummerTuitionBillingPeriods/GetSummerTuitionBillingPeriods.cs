using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.SummerTuitionBilling.Common;
using Domain.Common;

namespace Application.Reports.Others.SummerTuitionBilling.Queries.GetSummerTuitionBillingPeriods;

public sealed record GetSummerTuitionBillingPeriods : IRequest<ApiResponse<SummerTuitionBillingPeriodsDTO>>;

public sealed class GetSummerTuitionBillingPeriodsHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetSummerTuitionBillingPeriods, ApiResponse<SummerTuitionBillingPeriodsDTO>>
{
    public async Task<ApiResponse<SummerTuitionBillingPeriodsDTO>> Handle(GetSummerTuitionBillingPeriods request, CancellationToken ct)
    {
        var periods = await SummerTuitionPeriods.LoadAsync(procedures, ct);
        return responses.Success(new SummerTuitionBillingPeriodsDTO(
            periods.Select(period => new SummerTuitionBillingPeriodDTO(period.Code, period.Label)).ToArray(),
            periods.Length == 0 ? null : periods[0].Code));
    }
}
