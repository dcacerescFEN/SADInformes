using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.GraduateSurveyTeachers.Common;
using Domain.Common;

namespace Application.Reports.Others.GraduateSurveyTeachers.Queries.GetGraduateSurveyTeacherFilters;

public sealed record GetGraduateSurveyTeacherFilters : IRequest<ApiResponse<GraduateSurveyTeacherFiltersDTO>>;

public sealed class GetGraduateSurveyTeacherFiltersHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetGraduateSurveyTeacherFilters, ApiResponse<GraduateSurveyTeacherFiltersDTO>>
{
    public async Task<ApiResponse<GraduateSurveyTeacherFiltersDTO>> Handle(
        GetGraduateSurveyTeacherFilters request, CancellationToken cancellationToken)
    {
        var periods = await GraduateSurveyTeacherCatalogue.Periods(procedures, cancellationToken);
        return responses.Success(new GraduateSurveyTeacherFiltersDTO(
            GraduateSurveyTeacherCatalogue.Careers.Select(row => new GraduateSurveyTeacherOptionDTO(row.Value, row.Text)).ToArray(),
            periods.Select(row => new GraduateSurveyTeacherOptionDTO(row.Periodo!, row.PeriodoLargo ?? row.Periodo!)).ToArray()));
    }
}
