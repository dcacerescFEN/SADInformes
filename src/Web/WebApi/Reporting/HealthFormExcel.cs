using Application.Reports.Others.HealthForm.Queries.GetHealthForm;

namespace WebApi.Reporting;

internal static class HealthFormExcel
{
    private static readonly string[] Headers =
    [
        "Nombre", "Peso", "Estatura", "Previsión", "Contacto", "Trasladar", "Diabetes", "Hipertensión",
        "Colesterol", "Sobrepeso", "Enfermedad familiar", "Hábitos", "Enfermedad importante", "Alergia",
        "Cirugía", "Antecedentes psiquiátricos", "Medicamentos", "Síntomas",
    ];

    public static byte[] Create(IEnumerable<HealthFormRowDTO> rows) =>
        TextWorkbook.Create("Formulario Salud", Headers, rows.Select(row => new string?[]
        {
            row.Name, row.Weight, row.Height, row.Coverage, row.Contact, row.Transfer, row.Diabetes,
            row.Hypertension, row.Cholesterol, row.Overweight, row.FamilyIllness, row.Habits,
            row.MajorIllness, row.Allergy, row.Surgery, row.PsychiatricHistory, row.Medication, row.Symptoms,
        }));
}
