using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.CausalElimination.Common;
using Domain.Common;

namespace Application.Reports.Regulation.CausalElimination.Queries.GetCausalEliminationFilters;

public sealed record GetCausalEliminationFilters
    : IRequest<ApiResponse<CausalEliminationFiltersDTO>>;

public sealed class GetCausalEliminationFiltersHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetCausalEliminationFilters, ApiResponse<CausalEliminationFiltersDTO>>
{
    public async Task<ApiResponse<CausalEliminationFiltersDTO>> Handle(
        GetCausalEliminationFilters request, CancellationToken cancellationToken)
    {
        // Same legacy call the page used to fill its period drop-down.
        var periods = await procedures.SpRec_PeriodosAcademicosAsync(
            "20040", 0, "NO", "SEMESTRAL", cancellationToken: cancellationToken) ?? [];

        var options = periods
            .Select(row => CausalEliminationRules.Text(row.Periodo))
            .Where(period => period.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(period => new CausalEliminationOptionDTO(period, period))
            .ToArray();

        return responses.Success(new CausalEliminationFiltersDTO(options));
    }
}
