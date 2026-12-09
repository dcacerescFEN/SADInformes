namespace Application.Reports.Accreditation.PublicationMaster.Common;

public static class PublicationDocumentRules
{
    public static bool IsAccepted(string? status) => status == "ACEPTADO";
    public static string FileName(int publicationId) => FormattableString.Invariant($"paper{publicationId}.pdf");
}
