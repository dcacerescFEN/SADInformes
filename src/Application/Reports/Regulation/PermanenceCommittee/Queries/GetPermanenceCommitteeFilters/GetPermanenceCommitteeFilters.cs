using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.PermanenceCommittee.Common;
using Domain.Common;

namespace Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommitteeFilters;

public sealed record GetPermanenceCommitteeFilters(string? Period, string? Career)
    : IRequest<ApiResponse<PermanenceCommitteeFiltersDTO>>;

public sealed class GetPermanenceCommitteeFiltersHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetPermanenceCommitteeFilters, ApiResponse<PermanenceCommitteeFiltersDTO>>
{
    public async Task<ApiResponse<PermanenceCommitteeFiltersDTO>> Handle(
        GetPermanenceCommitteeFilters request, CancellationToken cancellationToken)
    {
        var period = PermanenceCommitteeRules.Period(request.Period);
        var career = PermanenceCommitteeRules.Career(request.Career);

        var causal = await procedures.SpRec_PeriodosCausalesComiteAsync(
            cancellationToken: cancellationToken) ?? [];

        // El legacy caía a los períodos académicos cuando no había períodos
        // causales y rotulaba cada opción con su propio código.
        var periods = causal.Count > 0
            ? Periods(causal.Select(row => (row.Periodo, row.PeriodoLargo)))
            : Periods(await AcademicPeriods(cancellationToken));

        var years = await procedures.SpRec_AnnosIngresoCausalEliminacionComiteAsync(
            period, career, cancellationToken: cancellationToken) ?? [];

        return responses.Success(new PermanenceCommitteeFiltersDTO(
            periods,
            Options(years.Select(row => row.AnioIngreso)),
            Options(PermanenceCommitteeRules.Careers)));
    }

    private async Task<(string? Value, string? Label)[]> AcademicPeriods(
        CancellationToken cancellationToken)
    {
        var rows = await procedures.SpRec_PeriodosAcademicosAsync(
            "20260", 0, "NO", "SEMESTRAL", cancellationToken: cancellationToken) ?? [];
        return rows.Select(row => (row.Periodo, row.Periodo)).ToArray();
    }

    // Los períodos causales son sólo períodos reales: el frontend selecciona el
    // primero, así que no se agrega una opción sintética "Todos".
    private static PermanenceCommitteeOptionDTO[] Periods(
        IEnumerable<(string? Value, string? Label)> rows) =>
    [
        .. rows
            .Select(row => (Value: row.Value?.Trim() ?? "", Label: row.Label?.Trim() ?? ""))
            .Where(row => row.Value.Length > 0)
            .DistinctBy(row => row.Value, StringComparer.OrdinalIgnoreCase)
            .Select(row => new PermanenceCommitteeOptionDTO(
                row.Value, row.Label.Length > 0 ? row.Label : row.Value)),
    ];

    private static PermanenceCommitteeOptionDTO[] Options(IEnumerable<string?> values) =>
    [
        new("", "Todos"),
        .. values
            .Select(value => value?.Trim() ?? "")
            .Where(value => value.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(value => new PermanenceCommitteeOptionDTO(value, value)),
    ];

    private static PermanenceCommitteeOptionDTO[] Options(
        IReadOnlyList<(string Value, string Text)> catalog) =>
        catalog.Select(entry => new PermanenceCommitteeOptionDTO(entry.Value, entry.Text)).ToArray();
}
