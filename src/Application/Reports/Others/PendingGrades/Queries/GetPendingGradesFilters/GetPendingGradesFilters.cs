using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.PendingGrades.Common;
using Domain.Common;

namespace Application.Reports.Others.PendingGrades.Queries.GetPendingGradesFilters;

public sealed record GetPendingGradesFilters : IRequest<ApiResponse<PendingGradesFiltersDTO>>;

public sealed class GetPendingGradesFiltersHandler(
    ISadContextProcedures procedures, IAuthService auth, IApiResponseService responses)
    : IRequestHandler<GetPendingGradesFilters, ApiResponse<PendingGradesFiltersDTO>>
{
    public async Task<ApiResponse<PendingGradesFiltersDTO>> Handle(
        GetPendingGradesFilters request, CancellationToken cancellationToken)
    {
        var periods = await PendingGradesCatalogues.GetPeriods(procedures, cancellationToken);
        var executives = await PendingGradesCatalogues.GetExecutives(procedures, cancellationToken);
        var currentUser = auth.UserName?.Trim();
        var defaultExecutive = executives.FirstOrDefault(row =>
            string.Equals(row.Usuario, currentUser, StringComparison.OrdinalIgnoreCase))?.Usuario
            ?? executives.FirstOrDefault()?.Usuario;

        return responses.Success(new PendingGradesFiltersDTO(
            periods.Select(row => new PendingGradesOptionDTO(row.Periodo!, row.PeriodoLargo ?? row.Periodo!)).ToArray(),
            executives.Select(row => new PendingGradesOptionDTO(row.Usuario!, row.Usuario!)).ToArray(),
            defaultExecutive));
    }
}
