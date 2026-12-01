using System.Globalization;
using Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommittee;

namespace WebApi.Reporting;

public static class PermanenceCommitteeExcel
{
    private static readonly string[] Headers =
    [
        "Código", "Nombre", "Carrera", "Año Ingreso", "Créditos Aprobados",
        "Créditos Reprobados", "Promedio", "Posición", "Resolución", "Autoridad",
        "Observación", "Fecha Comité",
    ];

    public static byte[] Create(IReadOnlyList<PermanenceCommitteeRowDTO> rows) =>
        TextWorkbook.Create("Comite permanencia", Headers, rows.Select(row => new string?[]
        {
            row.StudentCode,
            row.Name,
            row.Career,
            row.EntryYear,
            row.ApprovedCredits.ToString(CultureInfo.InvariantCulture),
            row.FailedCredits.ToString(CultureInfo.InvariantCulture),
            row.WeightedAverage.ToString("0.000", CultureInfo.InvariantCulture),
            row.RelativePosition.ToString("0.000", CultureInfo.InvariantCulture),
            row.Resolution,
            row.Authority,
            row.Observation,
            row.CommitteeDate,
        }));
}
