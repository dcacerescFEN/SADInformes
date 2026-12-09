using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Common.Settings;
using Application.Reports.See.RecordRequestBase.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.See.RecordRequestBase.Queries.GetRecordRequestBaseFilters;

public sealed record GetRecordRequestBaseFilters : IRequest<ApiResponse<RecordRequestBaseFiltersDTO>>;

public sealed class GetRecordRequestBaseFiltersHandler(
    ISadContext context, AcademicPeriodSettings settings, IApiResponseService responses)
    : IRequestHandler<GetRecordRequestBaseFilters, ApiResponse<RecordRequestBaseFiltersDTO>>
{
    public async Task<ApiResponse<RecordRequestBaseFiltersDTO>> Handle(GetRecordRequestBaseFilters request, CancellationToken ct)
    {
        var catalog = await RecordRequestBasePeriods.Eligible(context)
            .OrderByDescending(row => row.Periodo)
            .Select(row => new { row.Periodo, row.InicioPeriodo, row.FinPeriodo })
            .ToListAsync(ct);
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var defaultPeriod = catalog.FirstOrDefault(row => row.Periodo == settings.DefaultPeriod)?.Periodo
            ?? catalog.Where(row => row.InicioPeriodo < tomorrow && row.FinPeriodo >= today)
                .OrderByDescending(row => row.InicioPeriodo).FirstOrDefault()?.Periodo
            ?? catalog.FirstOrDefault()?.Periodo;
        return responses.Success(new RecordRequestBaseFiltersDTO(catalog.Select(row => row.Periodo).ToArray(), defaultPeriod));
    }
}
