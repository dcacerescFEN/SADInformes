namespace Application.Reports.Ceremony.LicenseFiles.Queries.GetLicenseFiles;

public sealed record LicenseFileRowDTO(
    string StudentCode, string Rut, string Name, string StudentType, string Decree,
    string Mention, string MailFen, string MailPersonal, string Phone,
    string DetectionDate, string Promotion, string Note, string OpeningRequestDate,
    string OpeningDate, string ResolutionDate);
