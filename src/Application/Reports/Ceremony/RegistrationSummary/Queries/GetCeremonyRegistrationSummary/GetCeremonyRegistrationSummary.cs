using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Ceremony.RegistrationStatus.Common;
using Domain.Common;

namespace Application.Reports.Ceremony.RegistrationSummary.Queries.GetCeremonyRegistrationSummary;

public sealed record GetCeremonyRegistrationSummary(string? Period)
    : IRequest<ApiResponse<CeremonyRegistrationSummaryDTO>>;

public sealed class GetCeremonyRegistrationSummaryHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetCeremonyRegistrationSummary, ApiResponse<CeremonyRegistrationSummaryDTO>>
{
    public async Task<ApiResponse<CeremonyRegistrationSummaryDTO>> Handle(
        GetCeremonyRegistrationSummary request, CancellationToken cancellationToken)
    {
        var period = CeremonyRegistrationRules.Period(request.Period);
        var rows = (await procedures.SpRec_CeremoniaTitulacionEstadisticasAsync(
                period, cancellationToken: cancellationToken) ?? [])
            .Select(row => new CeremonyRegistrationSummaryRowDTO(
                (row.Carrera ?? "").Trim(), (row.Mencion ?? "").Trim(),
                (row.Estado ?? "").Trim(), row.Alumnos ?? 0))
            .ToArray();
        return responses.Success(new CeremonyRegistrationSummaryDTO(
            period, rows, rows.Sum(row => row.Students)));
    }
}
