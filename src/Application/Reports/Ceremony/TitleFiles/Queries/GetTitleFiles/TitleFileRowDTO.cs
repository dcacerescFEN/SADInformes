namespace Application.Reports.Ceremony.TitleFiles.Queries.GetTitleFiles;

public sealed record TitleFileRowDTO(
    string StudentCode, string Rut, string Name, string StudentType, string Decree,
    string Mention, string MailFen, string MailPersonal, string Phone,
    string DetectionDate, string CoursePromotion, string Note, string TitlePromotion,
    string OpeningRequestDate, string OpeningDate, string ResolutionDate,
    string CeremonyPeriod, string CeremonyState, string ExamPeriod);
