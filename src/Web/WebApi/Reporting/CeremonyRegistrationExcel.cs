using Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationStatus;

namespace WebApi.Reporting;

public static class CeremonyRegistrationExcel
{
    public static byte[] Create(IReadOnlyList<CeremonyRegistrationRowDTO> rows) =>
        TextWorkbook.Create("Ceremonia",
            ["Nombre", "Rut", "Tipo Alumno", "Mención", "Estado", "Fecha Llenó Formulario",
                "Correo Fen", "Correo Personal", "Celular", "nota", "Numero Actualizado",
                "Fecha Resolucion", "Promoción", "Fecha Actualización Funcionario"],
            rows.Select(row => (IReadOnlyList<string?>)
            [
                row.Name, row.Rut, row.StudentType, row.Mention, row.State, row.FormDate,
                row.EmailFen, row.EmailPersonal, row.Mobile, row.Note, row.UpdateNumber,
                row.ResolutionDate, row.Promotion, row.UpdatedAt,
            ]));
}
