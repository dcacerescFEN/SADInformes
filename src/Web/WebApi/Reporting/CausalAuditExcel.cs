using Application.Reports.Regulation.CausalAudit.Queries.GetCausalAudit;

namespace WebApi.Reporting;

public static class CausalAuditExcel
{
    private static readonly string[] Headers =
    [
        "Codigo Alumno", "Nombre", "Carrera", "Situacion Academica",
        "Periodo Causal", "Estado Auditoria", "Usuario Confirma", "Fecha Confirma",
    ];

    public static byte[] Create(IReadOnlyList<CausalAuditRowDTO> rows) =>
        TextWorkbook.Create("Auditoria causal", Headers, rows.Select(row => new string?[]
        {
            row.StudentCode, row.Name, row.Career, row.AcademicSituation,
            row.CausalPeriod, row.AuditStatus, row.ConfirmedBy, row.ConfirmedAt,
        }));
}
