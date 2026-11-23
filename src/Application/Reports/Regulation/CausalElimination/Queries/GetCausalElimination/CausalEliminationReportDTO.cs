namespace Application.Reports.Regulation.CausalElimination.Queries.GetCausalElimination;

public sealed record CausalEliminationReportDTO(
    string Period,
    CausalEliminationRowDTO[] Rows);
