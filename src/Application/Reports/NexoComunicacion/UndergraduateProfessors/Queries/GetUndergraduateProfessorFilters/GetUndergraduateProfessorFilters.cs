using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Common.Settings;
using Application.Reports.NexoComunicacion.UndergraduateProfessors.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.NexoComunicacion.UndergraduateProfessors.Queries.GetUndergraduateProfessorFilters;

public sealed record GetUndergraduateProfessorFilters : IRequest<ApiResponse<UndergraduateProfessorFiltersDTO>>;

public sealed class GetUndergraduateProfessorFiltersHandler(
    ISadContext context, AcademicPeriodSettings settings, IApiResponseService responses)
    : IRequestHandler<GetUndergraduateProfessorFilters, ApiResponse<UndergraduateProfessorFiltersDTO>>
{
    public async Task<ApiResponse<UndergraduateProfessorFiltersDTO>> Handle(
        GetUndergraduateProfessorFilters request, CancellationToken ct)
    {
        var catalog = await UndergraduateProfessorPeriods.Eligible(context)
            .OrderByDescending(row => row.Periodo)
            .Select(row => new { row.Periodo, row.InicioPeriodo, row.FinPeriodo })
            .ToListAsync(ct);
        var today = DateTime.Today;
        var defaultPeriod = catalog.FirstOrDefault(row => row.Periodo == settings.DefaultPeriod)?.Periodo
            ?? catalog.Where(row => row.InicioPeriodo < today.AddDays(1) && row.FinPeriodo >= today)
                .OrderByDescending(row => row.InicioPeriodo).FirstOrDefault()?.Periodo;
        return responses.Success(new UndergraduateProfessorFiltersDTO(
            catalog.Select(row => row.Periodo).ToArray(), defaultPeriod));
    }
}
