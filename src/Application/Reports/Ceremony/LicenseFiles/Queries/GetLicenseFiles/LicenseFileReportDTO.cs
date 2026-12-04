namespace Application.Reports.Ceremony.LicenseFiles.Queries.GetLicenseFiles;

public sealed record LicenseFileReportDTO(
    int Option, string Career, string Mention, string Period,
    IReadOnlyList<LicenseFileRowDTO> Rows);
