using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Accreditation.Common;
using Domain.Common;

namespace Application.Reports.Accreditation.DepartmentPublications.Queries.GetDepartmentPublicationYears;

public sealed record GetDepartmentPublicationYears : IRequest<ApiResponse<DepartmentPublicationYearsDTO>>;

public sealed class GetDepartmentPublicationYearsHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetDepartmentPublicationYears, ApiResponse<DepartmentPublicationYearsDTO>>
{
    public async Task<ApiResponse<DepartmentPublicationYearsDTO>> Handle(
        GetDepartmentPublicationYears request, CancellationToken cancellationToken)
    {
        var years = await AccreditationYears.List(procedures, cancellationToken);
        return responses.Success(new DepartmentPublicationYearsDTO(years));
    }
}
