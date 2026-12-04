using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;

namespace Application.Reports.Ceremony.LicenseFiles.Queries.GetLicenseFileFilters;

public sealed record LicenseFileOptionDTO(string Value, string Text);
public sealed record LicenseFileFiltersDTO(
    IReadOnlyList<LicenseFileOptionDTO> Careers,
    IReadOnlyList<LicenseFileOptionDTO> Mentions,
    IReadOnlyList<LicenseFileOptionDTO> Periods,
    IReadOnlyList<LicenseFileOptionDTO> Options);

public sealed record GetLicenseFileFilters : IRequest<ApiResponse<LicenseFileFiltersDTO>>;

public sealed class GetLicenseFileFiltersHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetLicenseFileFilters, ApiResponse<LicenseFileFiltersDTO>>
{
    public async Task<ApiResponse<LicenseFileFiltersDTO>> Handle(
        GetLicenseFileFilters request, CancellationToken cancellationToken)
    {
        var periods = (await procedures.SpRec_PeriodosAcademicosAsync(
                "20082", 0, "NO", "SEMESTRAL", cancellationToken: cancellationToken) ?? [])
            .Where(row => !string.IsNullOrWhiteSpace(row.Periodo))
            .Select(row => new LicenseFileOptionDTO(row.Periodo!.Trim(),
                row.PeriodoLargo?.Trim() ?? row.Periodo!.Trim()))
            .Prepend(new LicenseFileOptionDTO("99999", "Todos"))
            .ToArray();
        return responses.Success(new LicenseFileFiltersDTO(
            [new("TODAS", "TODAS"), new("IC", "Ingeniería Comercial"),
                new("IICG", "Ingeniero en Información y Control de Gestión"), new("CA", "Contador Auditor")],
            [new("TODAS", "Todas"), new("MA", "Mención Administración"), new("ME", "Mención Economía"), new("NA", "NA")],
            periods,
            [new("1", "Pueden Abrir Expediente"), new("2", "Expedientes en Proceso"),
                new("3", "Licenciaturas con Resolución")]));
    }
}
