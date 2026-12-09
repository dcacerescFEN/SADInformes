namespace Application.Reports.Others.ExtracurricularOrganizations.Queries.GetExtracurricularParticipants;

public sealed record ExtracurricularParticipantRowDTO(
    string? Name, string PhotoUrl, string? Period, string? Organization, string? Role, string? Observations,
    string StudentCode, string Career, string? Situation, int? ApprovedUnits, int? FailedUnits,
    string? PreviousPeriod, decimal? PreviousAverage, decimal? CumulativeAverage);

public sealed record ExtracurricularParticipantsDTO(
    IReadOnlyList<ExtracurricularParticipantRowDTO> Rows, string DefaultPhotoUrl);
