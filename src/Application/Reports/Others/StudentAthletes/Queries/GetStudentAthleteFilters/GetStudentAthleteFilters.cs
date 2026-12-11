using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.StudentAthletes.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Others.StudentAthletes.Queries.GetStudentAthleteFilters;

public sealed record GetStudentAthleteFilters : IRequest<ApiResponse<StudentAthleteFiltersDTO>>;

public sealed class GetStudentAthleteFiltersHandler(
    ISadContext context, IAcademicPeriodSettings settings, IApiResponseService responses)
    : IRequestHandler<GetStudentAthleteFilters, ApiResponse<StudentAthleteFiltersDTO>>
{
    public async Task<ApiResponse<StudentAthleteFiltersDTO>> Handle(GetStudentAthleteFilters request, CancellationToken ct)
    {
        var periods = await StudentAthleteCatalog.Periods(context).OrderByDescending(period => period).ToArrayAsync(ct);
        var disciplines = await StudentAthleteCatalog.Disciplines(context)
            .OrderBy(row => row.Nombre)
            .Select(row => new StudentAthleteDisciplineDTO(row.DisciplinaId, row.Nombre))
            .ToArrayAsync(ct);

        var defaultPeriod = Array.Find(periods, period => period == settings.DefaultPeriod);

        return responses.Success(new StudentAthleteFiltersDTO(
            periods.Select(period => new StudentAthletePeriodDTO(period, StudentAthleteCatalog.PeriodLabel(period))).ToArray(),
            disciplines, defaultPeriod));
    }
}
