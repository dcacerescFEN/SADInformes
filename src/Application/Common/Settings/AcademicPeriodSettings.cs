namespace Application.Common.Settings;

public sealed class AcademicPeriodSettings
{
    public string? DefaultPeriod { get; private set; }

    public void Initialize(string? defaultPeriod) => DefaultPeriod = defaultPeriod?.Trim();
}
