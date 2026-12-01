namespace Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommittee;

public sealed record PermanenceCommitteeReportDTO(
    string Period,
    string EntryYear,
    string Career,
    IReadOnlyList<PermanenceCommitteeRowDTO> Rows);
