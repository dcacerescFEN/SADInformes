using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;
using static Application.Reports.Others.SportsTeamStudents.Common.SportsTeamStudentFilters;

namespace Application.Reports.Others.SportsTeamStudents.Queries.GetSportsTeamStudentFilters;

public sealed record GetSportsTeamStudentFilters : IRequest<ApiResponse<SportsTeamStudentFiltersDTO>>;

public sealed class GetSportsTeamStudentFiltersHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetSportsTeamStudentFilters, ApiResponse<SportsTeamStudentFiltersDTO>>
{
    public async Task<ApiResponse<SportsTeamStudentFiltersDTO>> Handle(GetSportsTeamStudentFilters request, CancellationToken ct)
    {
        var periods = await Periods(procedures, ct);
        var teams = await Teams(procedures, ct);
        return responses.Success(new SportsTeamStudentFiltersDTO(
            periods.Select(period => new SportsTeamStudentOptionDTO(period, period == AllPeriods ? "Todos" : period)).ToArray(),
            teams.Select(team => new SportsTeamStudentOptionDTO(team, team == AllTeams ? "Todas" : team)).ToArray(),
            periods.Length > 1 ? periods[1] : AllPeriods, AllTeams));
    }
}
