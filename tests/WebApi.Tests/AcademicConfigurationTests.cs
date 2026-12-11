using System.Threading.Channels;
using Application.Common.Interfaces;
using Domain.Entities.Sad.Tables.dbo;
using Infrastructure;
using Infrastructure.Configuration;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace WebApi.Tests;

public sealed class AcademicConfigurationTests
{
    [Fact]
    public async Task Refreshes_at_startup_and_on_the_next_santiago_calendar_day()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var clock = new TestClock(new DateTimeOffset(2026, 12, 11, 2, 59, 0, TimeSpan.Zero));
        var firstDay = new DateTime(2026, 12, 10);
        var options = new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new SadContext(options);
        context.PeriodosAcademicos.AddRange(
            Period("20261", "SEMESTRAL", firstDay.AddDays(-20), firstDay),
            Period("20262", "semestral", firstDay.AddHours(12), firstDay.AddHours(23)),
            Period("2026F", "OTRO", firstDay, firstDay.AddDays(5)),
            Period("20270", "SEMESTRAL", firstDay.AddDays(1), firstDay.AddDays(1)));
        await context.SaveChangesAsync(timeout.Token);

        await using var services = new ServiceCollection()
            .AddLogging()
            .AddInfrastructureServices(new ConfigurationBuilder().Build())
            .AddSingleton<TimeProvider>(clock)
            .AddSingleton<IHostEnvironment>(new HostingEnvironment { EnvironmentName = Environments.Production })
            .AddScoped<ISadContext>(_ => new SadContext(options))
            .AddScoped<AppConfigContext>(_ => throw new InvalidOperationException("AppConfig no debe consultarse al refrescar el semestre."))
            .BuildServiceProvider();
        var service = Assert.Single(services.GetServices<IHostedService>().OfType<AcademicConfigurationRefreshService>());
        var settings = services.GetRequiredService<IAcademicPeriodSettings>();
        await service.StartAsync(timeout.Token);
        Assert.Equal("20262", settings.DefaultPeriod);
        var midnight = await clock.Delays.Reader.ReadAsync(timeout.Token);
        Assert.Equal(TimeSpan.FromMinutes(1), midnight.Delay);

        clock.Advance(midnight);
        var followingDay = await clock.Delays.Reader.ReadAsync(timeout.Token);
        Assert.Equal("20270", settings.DefaultPeriod);
        Assert.Equal(TimeSpan.FromDays(1), followingDay.Delay);

        clock.Advance(followingDay);
        await clock.Delays.Reader.ReadAsync(timeout.Token);
        Assert.Null(settings.DefaultPeriod);
        await service.StopAsync(timeout.Token);
    }

    [Fact]
    public async Task Keeps_the_last_published_semester_when_the_academic_query_fails()
    {
        var clock = new TestClock(new DateTimeOffset(2026, 12, 11, 12, 0, 0, TimeSpan.Zero));
        var settings = new AcademicPeriodSettings(clock, NullLogger<AcademicPeriodSettings>.Instance);
        await using var configured = new SadContext(new DbContextOptionsBuilder<SadContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var today = new DateTime(2026, 12, 11);
        configured.PeriodosAcademicos.Add(Period("20262", "SEMESTRAL", today, today));
        await configured.SaveChangesAsync();
        await settings.RefreshAsync(configured);
        Assert.Equal("20262", settings.DefaultPeriod);

        await using var unavailable = new SadContext(new DbContextOptionsBuilder<SadContext>().Options);
        await settings.RefreshAsync(unavailable);

        Assert.Equal("20262", settings.DefaultPeriod);
    }

    private static PeriodoAcademico Period(string code, string type, DateTime start, DateTime end) =>
        new() { Periodo = code, Tipo = type, InicioPeriodo = start, FinPeriodo = end };

    private sealed class TestClock(DateTimeOffset utcNow) : TimeProvider
    {
        public Channel<ScheduledDelay> Delays { get; } = Channel.CreateUnbounded<ScheduledDelay>();

        public override DateTimeOffset GetUtcNow() => utcNow;

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            Delays.Writer.TryWrite(new ScheduledDelay(dueTime, callback, state));
            return new TestTimer();
        }

        public void Advance(ScheduledDelay scheduled)
        {
            utcNow += scheduled.Delay;
            scheduled.Callback(scheduled.State);
        }

        public sealed record ScheduledDelay(TimeSpan Delay, TimerCallback Callback, object? State);

        private sealed class TestTimer : ITimer
        {
            public bool Change(TimeSpan dueTime, TimeSpan period) => true;
            public void Dispose() { }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }
    }
}

internal sealed record FixedAcademicPeriodSettings(string? DefaultPeriod) : IAcademicPeriodSettings;
