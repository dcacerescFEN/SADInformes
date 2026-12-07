using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.TeachingManagement.TeachingLoad.Common;
using Domain.Common;

namespace Application.Reports.TeachingManagement.TeachingLoad.Queries.GetTeachingLoadFilters;

public sealed record GetTeachingLoadFilters : IRequest<ApiResponse<TeachingLoadFiltersDTO>>;

public sealed class GetTeachingLoadFiltersHandler(ISadContextProcedures procedures, IAuthService auth, IApiResponseService responses)
    : IRequestHandler<GetTeachingLoadFilters, ApiResponse<TeachingLoadFiltersDTO>>
{
    public async Task<ApiResponse<TeachingLoadFiltersDTO>> Handle(
        GetTeachingLoadFilters request, CancellationToken cancellationToken)
    {
        var departments = await TeachingLoadDepartments.ForCurrentUser(procedures, auth, cancellationToken);
        var periods = await procedures.SpRec_PeriodosAcademicosProgramacionAsync(
            "20090", 0, "NO", "PREGRADO", cancellationToken: cancellationToken) ?? [];

        return responses.Success(new TeachingLoadFiltersDTO(
            periods.Where(row => !string.IsNullOrWhiteSpace(row.Periodo))
                .Select(row => new TeachingLoadOptionDTO(row.Periodo.Trim(), row.PeriodoLargo?.Trim() is { Length: > 0 } label
                    ? label : row.Periodo.Trim()))
                .DistinctBy(option => option.Value)
                .ToArray(),
            departments.Where(row => !string.IsNullOrWhiteSpace(row.Departamento))
                .Select(row => new TeachingLoadOptionDTO(row.Departamento!.Trim(), row.Sigla?.Trim() is { Length: > 0 } label
                    ? label : row.Departamento!.Trim()))
                .DistinctBy(option => option.Value, StringComparer.OrdinalIgnoreCase)
                .ToArray(),
            TeachingLoadRanks.Options.Select(rank => new TeachingLoadRankOptionDTO(
                rank.Value, rank.Text, rank.Category)).ToArray()));
    }
}
