namespace Application.Reports.Others.HealthForm.Common;

internal static class HealthFormPeriods
{
    public static bool IsValid(string value) => value.Length == 5 && value.All(char.IsAsciiDigit);
}
