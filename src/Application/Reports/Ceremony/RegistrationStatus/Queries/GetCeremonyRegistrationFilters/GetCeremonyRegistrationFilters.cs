using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Ceremony.RegistrationStatus.Common;
using Domain.Common;

namespace Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationFilters;

public sealed record GetCeremonyRegistrationFilters : IRequest<ApiResponse<CeremonyRegistrationFiltersDTO>>;

public sealed class GetCeremonyRegistrationFiltersHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetCeremonyRegistrationFilters, ApiResponse<CeremonyRegistrationFiltersDTO>>
{
    public async Task<ApiResponse<CeremonyRegistrationFiltersDTO>> Handle(
        GetCeremonyRegistrationFilters request, CancellationToken cancellationToken)
    {
        var periods = (await procedures.SpRec_PeriodosAcademicosAsync(
                "20082", 0, "NO", "SEMESTRAL", cancellationToken: cancellationToken) ?? [])
            .Where(row => !string.IsNullOrWhiteSpace(row.Periodo))
            .Select(row => new CeremonyRegistrationOptionDTO(
                row.Periodo!.Trim(), row.PeriodoLargo?.Trim() ?? row.Periodo!.Trim()))
            .ToArray();
        var careers = CeremonyRegistrationRules.Careers
            .Select(item => new CeremonyRegistrationOptionDTO(item.Value, item.Text)).ToArray();
        return responses.Success(new CeremonyRegistrationFiltersDTO(
            periods, careers, CeremonyRegistrationRules.States));
    }
}
