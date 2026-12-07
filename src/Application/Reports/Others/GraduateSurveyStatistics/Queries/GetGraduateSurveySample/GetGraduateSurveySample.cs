using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.GraduateSurveyStatistics.Common;
using Domain.Common;

namespace Application.Reports.Others.GraduateSurveyStatistics.Queries.GetGraduateSurveySample;

public sealed record GetGraduateSurveySample(string? Period, string? Career)
    : IRequest<ApiResponse<GraduateSurveySampleDTO>>;

public sealed class GetGraduateSurveySampleHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetGraduateSurveySample, ApiResponse<GraduateSurveySampleDTO>>
{
    public async Task<ApiResponse<GraduateSurveySampleDTO>> Handle(
        GetGraduateSurveySample request, CancellationToken cancellationToken)
    {
        var (period, career) = await GraduateSurveyCatalogue.Validate(
            procedures, request.Period, request.Career, cancellationToken);
        var sample = await procedures.SpRec_EncuestaEgresados_EstadisticasAsync(
            period, career, cancellationToken: cancellationToken) ?? [];
        var rows = sample.Select(row => new GraduateSurveySampleRowDTO(
            row.Tipo, row.Muestra ?? 0, row.EnProceso ?? 0, row.Contestadas ?? 0)).ToArray();

        return responses.Success(new GraduateSurveySampleDTO(rows,
            new GraduateSurveySampleRowDTO("Total", rows.Sum(row => row.Sample),
                rows.Sum(row => row.Incomplete), rows.Sum(row => row.Completed))));
    }
}
