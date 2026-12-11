namespace Application.Reports.Others.SummerTuitionBilling.Queries.GetSummerTuitionBilling;

public sealed record SummerTuitionBillingDTO(string Period, IReadOnlyList<SummerTuitionBillingRowDTO> Rows);

public sealed record SummerTuitionBillingRowDTO(
    string? Rut, string? Name, string? MiddleName, string? FirstLastName, string? SecondLastName,
    string? Street, string StreetNumber, string? Country, string? District, string? City, string CostCenter,
    int? Amount, string? Description, string? PaymentMethod, string AuthorizationCode, int? TransferAmount, string? Date);
