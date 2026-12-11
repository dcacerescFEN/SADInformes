using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.See.PartTimeProfessors.Common;
using Domain.Common;

namespace Application.Reports.See.PartTimeProfessors.Queries.GetPartTimeProfessorFilters;

public sealed record GetPartTimeProfessorFilters : IRequest<ApiResponse<PartTimeProfessorFiltersDTO>>;

public sealed class GetPartTimeProfessorFiltersHandler(
    ISadContextProcedures procedures, IAcademicPeriodSettings settings, IApiResponseService responses)
    : IRequestHandler<GetPartTimeProfessorFilters, ApiResponse<PartTimeProfessorFiltersDTO>>
{
    public async Task<ApiResponse<PartTimeProfessorFiltersDTO>> Handle(GetPartTimeProfessorFilters request, CancellationToken ct)
    {
        var periods = await PartTimeProfessorPeriods.LoadAsync(procedures, ct);
        var defaultPeriod = settings.DefaultPeriod;
        return responses.Success(new PartTimeProfessorFiltersDTO(
            periods.Select(period => new PartTimeProfessorPeriodDTO(period.Code, period.Label)).ToArray(),
            periods.Any(period => period.Code == defaultPeriod) ? defaultPeriod : null));
    }
}
