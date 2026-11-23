using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.CausalAudit.Common;
using Domain.Common;

namespace Application.Reports.Regulation.CausalAudit.Queries.GetCausalAuditFilters;

public sealed record GetCausalAuditFilters : IRequest<ApiResponse<CausalAuditFiltersDTO>>;

public sealed class GetCausalAuditFiltersHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetCausalAuditFilters, ApiResponse<CausalAuditFiltersDTO>>
{
    public async Task<ApiResponse<CausalAuditFiltersDTO>> Handle(
        GetCausalAuditFilters request, CancellationToken cancellationToken)
    {
        var causal = await procedures.SpRec_PeriodosCausalesComiteAsync(
            cancellationToken: cancellationToken) ?? [];

        // The legacy page fell back to the academic periods when the causal
        // periods were unavailable, labelling them with the period code.
        var periods = causal.Count > 0
            ? Periods(causal.Select(row => (row.Periodo, row.PeriodoLargo)))
            : Periods(await AcademicPeriods(cancellationToken));

        return responses.Success(new CausalAuditFiltersDTO(
            periods,
            Options(CausalAuditRules.Careers),
            Options(CausalAuditRules.States)));
    }

    private async Task<(string? Value, string? Label)[]> AcademicPeriods(
        CancellationToken cancellationToken)
    {
        var rows = await procedures.SpRec_PeriodosAcademicosAsync(
            "00000", 0, "NO", "%", cancellationToken: cancellationToken) ?? [];
        return rows.Select(row => (row.Periodo, row.Periodo)).ToArray();
    }

    private static CausalAuditOptionDTO[] Periods(
        IEnumerable<(string? Value, string? Label)> rows) =>
    [
        new("", "Todos"),
        .. rows
            .Select(row => (Value: row.Value?.Trim() ?? "", Label: row.Label?.Trim() ?? ""))
            .Where(row => row.Value.Length > 0)
            .DistinctBy(row => row.Value, StringComparer.OrdinalIgnoreCase)
            .Select(row => new CausalAuditOptionDTO(
                row.Value, row.Label.Length > 0 ? row.Label : row.Value)),
    ];

    private static CausalAuditOptionDTO[] Options(
        IReadOnlyList<(string Value, string Text)> catalog) =>
        catalog.Select(entry => new CausalAuditOptionDTO(entry.Value, entry.Text)).ToArray();
}
