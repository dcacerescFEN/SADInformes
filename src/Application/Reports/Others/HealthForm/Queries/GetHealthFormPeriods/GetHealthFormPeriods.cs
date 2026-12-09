using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.HealthForm.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Others.HealthForm.Queries.GetHealthFormPeriods;

public sealed record GetHealthFormPeriods : IRequest<ApiResponse<HealthFormPeriodsDTO>>;

public sealed class GetHealthFormPeriodsHandler(ISadContext sad, IApiResponseService responses)
    : IRequestHandler<GetHealthFormPeriods, ApiResponse<HealthFormPeriodsDTO>>
{
    public async Task<ApiResponse<HealthFormPeriodsDTO>> Handle(GetHealthFormPeriods request, CancellationToken ct)
    {
        var periods = await sad.Alumnos.AsNoTracking()
            .Select(student => student.SemIngresoDecreto).Distinct().OrderByDescending(period => period).ToListAsync(ct);
        return responses.Success(new HealthFormPeriodsDTO(periods.Where(HealthFormPeriods.IsValid).ToArray()));
    }
}
