using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.Configuration;

public sealed class AcademicConfigurationRefreshService(
    IServiceScopeFactory scopeFactory, TimeProvider clock, IHostEnvironment environment)
    : BackgroundService
{
    private DateTimeOffset startupDate;

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        if (environment.IsEnvironment("Testing")) return;

        startupDate = clock.GetUtcNow();
        await RefreshAsync(cancellationToken);
        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var lastAttempt = startupDate;
        while (!stoppingToken.IsCancellationRequested)
        {
            var now = clock.GetUtcNow();
            var next = NextRefresh(lastAttempt);
            if (next > now)
                await Task.Delay(next - now, clock, stoppingToken);

            lastAttempt = clock.GetUtcNow();
            await RefreshAsync(stoppingToken);
        }
    }

    private async Task RefreshAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var initialiser = scope.ServiceProvider.GetRequiredService<ConfigurationInitialiser>();
        await initialiser.RefreshAcademicAsync(cancellationToken);
    }

    private static DateTimeOffset NextRefresh(DateTimeOffset time)
    {
        var zone = AcademicPeriodSettings.SantiagoTimeZone;
        var next = TimeZoneInfo.ConvertTime(time, zone).Date.AddDays(1);
        while (zone.IsInvalidTime(next))
            next = next.AddMinutes(1);

        var offset = zone.IsAmbiguousTime(next) ? zone.GetAmbiguousTimeOffsets(next).Max() : zone.GetUtcOffset(next);
        return new DateTimeOffset(next, offset);
    }
}
