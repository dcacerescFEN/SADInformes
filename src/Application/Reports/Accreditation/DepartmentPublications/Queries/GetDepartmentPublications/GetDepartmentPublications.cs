using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;

namespace Application.Reports.Accreditation.DepartmentPublications.Queries.GetDepartmentPublications;

public sealed record GetDepartmentPublications(string? From, string? To) : IRequest<ApiResponse<DepartmentPublicationsDTO>>;

public sealed class GetDepartmentPublicationsHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetDepartmentPublications, ApiResponse<DepartmentPublicationsDTO>>
{
    private static readonly IReadOnlyList<string> Departments = ["Administración", "DCS", "Economía", "FEN"];
    private static readonly IReadOnlyList<string> Metrics = ["PRJ ISI", "PRJ Nacional", "PRJ Internacional", "Total PRJS", "OIC"];

    public async Task<ApiResponse<DepartmentPublicationsDTO>> Handle(
        GetDepartmentPublications request, CancellationToken cancellationToken)
    {
        if (!IsYear(request.From) || !IsYear(request.To))
            throw new ArgumentException("Seleccione años válidos.");
        if (string.CompareOrdinal(request.From, request.To) > 0)
            throw new ArgumentException("El año Desde debe ser anterior o igual al año Hasta.");

        var years = await procedures.SpRec_AcreditacionAñosAsync(cancellationToken: cancellationToken) ?? [];
        var availableYears = years.Select(row => row.Año?.Trim()).ToHashSet(StringComparer.Ordinal);
        if (!availableYears.Contains(request.From) || !availableYears.Contains(request.To))
            throw new ArgumentException("Seleccione años del catálogo de Acreditación.");

        var result = await procedures.SpRec_PublicacionesxDepartamentoXPicAsync(
            request.From, request.To, cancellationToken: cancellationToken) ?? [];
        var rows = result.Select(row => new DepartmentPublicationRowDTO(row.Año?.Trim() ?? "", [
            row.PRJ_ISI_DA ?? 0, row.PRJ_Nacional_DA ?? 0, row.PRJ_Internacional_no_ISI_DA ?? 0, row.PRJ_DA_Total ?? 0, row.PRJ_OIC_DA ?? 0,
            row.PRJ_ISI_DCS ?? 0, row.PRJ_Nacional_DCS ?? 0, row.PRJ_Internacional_no_ISI_DCS ?? 0, row.PRJ_DCS_Total ?? 0, row.PRJ_OIC_DCS ?? 0,
            row.PRJ_ISI_DE ?? 0, row.PRJ_Nacional_DE ?? 0, row.PRJ_Internacional_no_ISI_DE ?? 0, row.PRJ_DE_Total ?? 0, row.PRJ_OIC_DE ?? 0,
            row.PRJ_ISI_FEN ?? 0, row.PRJ_Nacional_FEN ?? 0, row.PRJ_Internacional_no_ISI_FEN ?? 0, row.PRJ_FEN_Total ?? 0, row.PRJ_OIC_FEN ?? 0,
        ])).ToArray();

        var totals = Enumerable.Range(0, Departments.Count * Metrics.Count)
            .Select(index => rows.Sum(row => (long)row.Values[index])).ToArray();
        return responses.Success(new DepartmentPublicationsDTO(Departments, Metrics, rows, totals));
    }

    private static bool IsYear(string? year) => year is { Length: 4 } && year.All(char.IsAsciiDigit);
}
