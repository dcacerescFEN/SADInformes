namespace Application.Reports.Others.SummerTuitionBilling.Queries.GetSummerTuitionBillingPeriods;

public sealed record SummerTuitionBillingPeriodsDTO(
    IReadOnlyList<SummerTuitionBillingPeriodDTO> Periods, string? DefaultPeriod);

public sealed record SummerTuitionBillingPeriodDTO(string Value, string Text);
