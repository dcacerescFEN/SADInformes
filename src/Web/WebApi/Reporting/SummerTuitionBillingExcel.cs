using Application.Reports.Others.SummerTuitionBilling.Queries.GetSummerTuitionBilling;

namespace WebApi.Reporting;

internal static class SummerTuitionBillingExcel
{
    private static readonly string[] Headers =
    [
        "Rut", "Nombre", "Segundo Nombre", "Apellido P", "Apellido M", "Calle", "Numero", "País",
        "Comuna", "Ciudad", "Centro de Costos", "Monto", "Glosa", "Medio de Pago", "Cod. Autorizacion",
        "MontoTransferencia", "Fecha",
    ];

    public static byte[] Create(IEnumerable<SummerTuitionBillingRowDTO> rows) =>
        TextWorkbook.CreateWithNumbers("Facturación Verano", Headers, rows.Select(row => new object?[]
        {
            row.Rut, row.Name, row.MiddleName, row.FirstLastName, row.SecondLastName, row.Street, row.StreetNumber,
            row.Country, row.District, row.City, row.CostCenter, row.Amount, row.Description, row.PaymentMethod,
            row.AuthorizationCode, row.TransferAmount, row.Date,
        }));
}
