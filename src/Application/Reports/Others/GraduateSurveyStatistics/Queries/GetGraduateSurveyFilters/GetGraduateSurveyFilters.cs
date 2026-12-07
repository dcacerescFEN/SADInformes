using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.GraduateSurveyStatistics.Common;
using Domain.Common;

namespace Application.Reports.Others.GraduateSurveyStatistics.Queries.GetGraduateSurveyFilters;

public sealed record GetGraduateSurveyFilters : IRequest<ApiResponse<GraduateSurveyFiltersDTO>>;

public sealed class GetGraduateSurveyFiltersHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetGraduateSurveyFilters, ApiResponse<GraduateSurveyFiltersDTO>>
{
    public async Task<ApiResponse<GraduateSurveyFiltersDTO>> Handle(
        GetGraduateSurveyFilters request, CancellationToken cancellationToken)
    {
        var periods = await GraduateSurveyCatalogue.Periods(procedures, cancellationToken);
        return responses.Success(new GraduateSurveyFiltersDTO(
            periods.Select(row => new GraduateSurveyPeriodDTO(row.Periodo!, row.PeriodoLargo ?? row.Periodo!)).ToArray(),
            GraduateSurveyCatalogue.Careers,
            GraduateSurveyCatalogue.Sections.Select(section =>
                new GraduateSurveySectionOptionDTO(section.Key, section.Name, section.Group)).ToArray()));
    }
}
