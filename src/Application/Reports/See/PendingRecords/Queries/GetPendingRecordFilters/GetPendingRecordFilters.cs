using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Common.Settings;
using Application.Reports.See.PendingRecords.Common;
using Domain.Common;

namespace Application.Reports.See.PendingRecords.Queries.GetPendingRecordFilters;

public sealed record GetPendingRecordFilters : IRequest<ApiResponse<PendingRecordFiltersDTO>>;

public sealed class GetPendingRecordFiltersHandler(
    ISadContextProcedures procedures, AcademicPeriodSettings settings, IApiResponseService responses)
    : IRequestHandler<GetPendingRecordFilters, ApiResponse<PendingRecordFiltersDTO>>
{
    public async Task<ApiResponse<PendingRecordFiltersDTO>> Handle(GetPendingRecordFilters request, CancellationToken ct)
    {
        var periods = await PendingRecordPeriods.Load(procedures, ct);
        var defaultPeriod = periods.FirstOrDefault(period => period == settings.DefaultPeriod) ?? periods.FirstOrDefault();
        return responses.Success(new PendingRecordFiltersDTO(periods, defaultPeriod));
    }
}
