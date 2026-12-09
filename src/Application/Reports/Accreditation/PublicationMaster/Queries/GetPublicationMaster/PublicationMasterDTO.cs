namespace Application.Reports.Accreditation.PublicationMaster.Queries.GetPublicationMaster;

public sealed record PublicationMasterRowDTO(
    int Id, string? Title, string? Journal, string? Year, string? Authors,
    string Detail, string Pic, string Stics, bool? Forthcoming, bool? HasDocument);
public sealed record PublicationMasterDTO(IReadOnlyList<PublicationMasterRowDTO> Rows, bool DocumentsVerified);
