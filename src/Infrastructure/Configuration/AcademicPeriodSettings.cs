using System.Data.Common;
using Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Configuration;

public sealed class AcademicPeriodSettings(TimeProvider clock, ILogger<AcademicPeriodSettings> logger)
    : IAcademicPeriodSettings
{
    internal static readonly TimeZoneInfo SantiagoTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/Santiago");

    private string? defaultPeriod;

    public string? DefaultPeriod => Volatile.Read(ref defaultPeriod);

    public async Task RefreshAsync(ISadContext context, CancellationToken cancellationToken = default)
    {
        var today = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), SantiagoTimeZone).Date;
        var tomorrow = today.AddDays(1);

        try
        {
            var activePeriods = await context.PeriodosAcademicos.AsNoTracking()
                .Where(period => period.InicioPeriodo < tomorrow && period.FinPeriodo >= today)
                .Select(period => new { period.Periodo, period.Tipo })
                .ToArrayAsync(cancellationToken);
            var semester = activePeriods
                .Where(period => string.Equals(period.Tipo, "SEMESTRAL", StringComparison.OrdinalIgnoreCase))
                .Select(period => period.Periodo.Trim())
                .Where(period => period.Length is >= 1 and <= 5)
                .OrderDescending(StringComparer.Ordinal)
                .FirstOrDefault();

            cancellationToken.ThrowIfCancellationRequested();
            Volatile.Write(ref defaultPeriod, semester);
        }
        catch (Exception error) when (error is DbException or InvalidOperationException or TimeoutException)
        {
            logger.LogWarning(error, "No se pudo actualizar el semestre vigente desde SAD.");
        }
    }
}
