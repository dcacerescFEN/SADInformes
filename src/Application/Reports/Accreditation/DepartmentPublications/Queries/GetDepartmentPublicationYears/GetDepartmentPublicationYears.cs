using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;

namespace Application.Reports.Accreditation.DepartmentPublications.Queries.GetDepartmentPublicationYears;

public sealed record GetDepartmentPublicationYears : IRequest<ApiResponse<DepartmentPublicationYearsDTO>>;

public sealed class GetDepartmentPublicationYearsHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetDepartmentPublicationYears, ApiResponse<DepartmentPublicationYearsDTO>>
{
    public async Task<ApiResponse<DepartmentPublicationYearsDTO>> Handle(
        GetDepartmentPublicationYears request, CancellationToken cancellationToken)
    {
        var rows = await procedures.SpRec_AcreditacionAñosAsync(cancellationToken: cancellationToken) ?? [];
        return responses.Success(new DepartmentPublicationYearsDTO(rows.Select(row => row.Año?.Trim())
            .OfType<string>().Where(year => year.Length == 4 && year.All(char.IsAsciiDigit)).Distinct().ToArray()));
    }
}
