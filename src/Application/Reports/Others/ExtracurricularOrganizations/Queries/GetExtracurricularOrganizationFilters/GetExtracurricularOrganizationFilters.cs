using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;
using static Application.Reports.Others.ExtracurricularOrganizations.Common.ExtracurricularOrganizationFilters;

namespace Application.Reports.Others.ExtracurricularOrganizations.Queries.GetExtracurricularOrganizationFilters;

public sealed record GetExtracurricularOrganizationFilters(string? Organization)
    : IRequest<ApiResponse<ExtracurricularOrganizationFiltersDTO>>;

public sealed class GetExtracurricularOrganizationFiltersHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetExtracurricularOrganizationFilters, ApiResponse<ExtracurricularOrganizationFiltersDTO>>
{
    public async Task<ApiResponse<ExtracurricularOrganizationFiltersDTO>> Handle(
        GetExtracurricularOrganizationFilters request, CancellationToken ct)
    {
        var organization = Value(request.Organization ?? All, "Seleccione un organismo válido.");
        var organizations = await Organizations(procedures, ct);
        if (!organizations.Contains(organization, StringComparer.Ordinal))
            throw new ArgumentException("Seleccione un organismo válido.");

        var periods = await Periods(procedures, organization, ct);
        return responses.Success(new ExtracurricularOrganizationFiltersDTO(
            organizations.Select(Option).ToArray(), periods.Select(Option).ToArray()));
    }

    private static ExtracurricularOrganizationOptionDTO Option(string value) =>
        new(value, value == All ? "Todos" : value);
}
