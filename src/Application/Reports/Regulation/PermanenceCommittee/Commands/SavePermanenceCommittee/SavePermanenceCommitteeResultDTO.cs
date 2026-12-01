namespace Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommittee;

public sealed record SavePermanenceCommitteeResultDTO(
    int Saved,
    int Observations,
    int Duplicates,
    int EmptyObservations,
    IReadOnlyList<string> Errors,
    string Message);
