using Application.Common.Interfaces;
using Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyStudents;

namespace Application.Reports.Ceremony.RegistrationStatus.Common;

internal static class CeremonyStudentRules
{
    public static async Task<IReadOnlyList<CeremonyStudentDTO>> SearchAsync(
        ISadContextProcedures procedures, ISadContext context, string period, string promotion,
        string career, string? text, CancellationToken cancellationToken)
    {
        var option = career == "Todos|NA"
            ? (Value: "Todos|NA", Text: "Todos", Type: "Todos", Mention: "NA", MentionFilter: (string?)null)
            : CeremonyRegistrationRules.Careers.FirstOrDefault(item => item.Value == career);
        if (option.Value is null) throw new ArgumentException("La carrera no es válida.");
        var search = (text ?? "").Trim();
        if (search.Length is > 0 and < 3)
            throw new ArgumentException("Ingrese al menos 3 caracteres para buscar.");
        var rows = await procedures.SpRec_CeremoniaTitulacionAlumnosDisponiblesAsync(
            promotion, period, option.Type, option.Mention, search,
            cancellationToken: cancellationToken) ?? [];
        // Un alumno con cualquier registro de ceremonia ya no se ofrece para agregar,
        // aunque el registro sea de un período anterior y esté NO CONFIRMADO.
        var alreadyAdded = context.CeremoniasTitulacionAlumnos
            .Select(row => row.CodAlumno)
            .ToHashSet(StringComparer.Ordinal);
        return rows.Where(row => !string.IsNullOrWhiteSpace(row.Cod_Alumno)
                && !alreadyAdded.Contains((row.Cod_Alumno ?? "").Trim())).Select(row =>
            new CeremonyStudentDTO(
                (row.Cod_Alumno ?? "").Trim(), (row.Nombre ?? "").Trim(), (row.Rut ?? "").Trim(),
                (row.Correo ?? "").Trim(), (row.Tipo_Alumno ?? "").Trim(),
                (row.Mencion ?? "").Trim(), row.Promedio?.ToString() ?? "",
                (row.Promocion ?? "").Trim(), (row.EstadoCeremonia ?? "").Trim()))
            .DistinctBy(row => row.StudentCode).ToArray();
    }
}
