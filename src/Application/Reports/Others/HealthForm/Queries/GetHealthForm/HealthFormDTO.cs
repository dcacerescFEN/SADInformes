namespace Application.Reports.Others.HealthForm.Queries.GetHealthForm;

public sealed record HealthFormRowDTO(
    string PhotoUrl, string? Name, string? Weight, string? Height, string Coverage, string Contact, string Transfer,
    string Diabetes, string Hypertension, string Cholesterol, string Overweight, string FamilyIllness, string Habits,
    string MajorIllness, string Allergy, string Surgery, string PsychiatricHistory, string Medication, string Symptoms);

public sealed record HealthFormDTO(IReadOnlyList<HealthFormRowDTO> Rows, string DefaultPhotoUrl);
