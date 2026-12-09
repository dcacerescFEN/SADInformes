using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Accreditation.Common;
using Application.Reports.Accreditation.DepartmentFacultyProduction.Common;
using Domain.Common;

namespace Application.Reports.Accreditation.DepartmentFacultyProduction.Queries.GetDepartmentFacultyProductionFilters;

public sealed record GetDepartmentFacultyProductionFilters : IRequest<ApiResponse<DepartmentFacultyProductionFiltersDTO>>;

public sealed class GetDepartmentFacultyProductionFiltersHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetDepartmentFacultyProductionFilters, ApiResponse<DepartmentFacultyProductionFiltersDTO>>
{
    public async Task<ApiResponse<DepartmentFacultyProductionFiltersDTO>> Handle(
        GetDepartmentFacultyProductionFilters request, CancellationToken cancellationToken) =>
        responses.Success(new DepartmentFacultyProductionFiltersDTO(
            await AccreditationYears.List(procedures, cancellationToken),
            FacultyProductionDepartments.Options.Select(option =>
                new DepartmentFacultyProductionOptionDTO(option.Value, option.Text)).ToArray()));
}
