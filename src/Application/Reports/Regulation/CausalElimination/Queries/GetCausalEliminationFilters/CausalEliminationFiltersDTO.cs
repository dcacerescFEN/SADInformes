namespace Application.Reports.Regulation.CausalElimination.Queries.GetCausalEliminationFilters;

public sealed record CausalEliminationFiltersDTO(
    IReadOnlyList<CausalEliminationOptionDTO> Periods);
