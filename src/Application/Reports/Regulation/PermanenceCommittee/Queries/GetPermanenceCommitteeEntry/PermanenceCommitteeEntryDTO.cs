namespace Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommitteeEntry;

public sealed record PermanenceCommitteeEntryDTO(
    string StudentCode,
    string RequestCode,
    string CausalPeriod,
    string Name,
    string Resolution,
    string Authority,
    string CommitteeDate,
    string Observation,
    bool Confirmed);
