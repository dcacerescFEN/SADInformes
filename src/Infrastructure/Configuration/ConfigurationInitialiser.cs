using System.Data.Common;
using System.Collections.ObjectModel;
using Application.Common.Interfaces;
using Infrastructure.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Configuration;

public static class InitialiserExtensions
{
    public static async Task InitialiseConfigurationAsync(this WebApplication app, IConfiguration configuration)
    {
        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<ConfigurationInitialiser>()
            .InitialiseAsync(configuration, app.Lifetime.ApplicationStopping);
    }
}

internal sealed record AppConfigSnapshot(
    IReadOnlyDictionary<string, string?> Values, bool AppConfigAvailable)
{
    public static readonly AppConfigSnapshot Unavailable = new(
        new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)), false);

    public string? GetValue(string key) => AppConfigAvailable ? Values.GetValueOrDefault(key) : null;
}

public sealed class ConfigurationInitialiser(
    IServiceProvider services,
    SiteSettings siteSettings,
    PostgraduateSettings postgraduateSettings,
    StudentPhotoSettings studentPhotoSettings,
    ReportingSettings reportingSettings,
    PublicationDocumentSettings publicationDocumentSettings,
    AcademicPeriodSettings academicPeriodSettings,
    ILogger<ConfigurationInitialiser> logger)
{
    private static readonly string[] Keys = SiteSettings.Keys
        .Append(PostgraduateSettings.UserConfigurationKey)
        .Append(StudentPhotoSettings.ConfigurationKey)
        .Append(PublicationDocumentSettings.ConfigurationKey)
        .Concat(ReportingSettings.Keys)
        .Concat(EmailSettings.Keys)
        .Select(key => key.ToLowerInvariant())
        .ToArray();

    public async Task InitialiseAsync(IConfiguration configuration, CancellationToken cancellationToken = default)
    {
        var application = configuration["ConfigureSite:ApplicationName"];
        var environment = configuration["ConfigureSite:EnvironmentName"];
        var source = await LoadAsync(application, environment, cancellationToken);

        cancellationToken.ThrowIfCancellationRequested();
        siteSettings.Configure(source, application, environment, logger);
        postgraduateSettings.Configure(source, logger);
        studentPhotoSettings.Configure(source, logger);
        publicationDocumentSettings.Configure(source);
        reportingSettings.Configure(source, logger);
        EmailSettings.Configure(source, logger);
    }

    public async Task RefreshAcademicAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var sadContext = services.GetRequiredService<ISadContext>();
            await academicPeriodSettings.RefreshAsync(sadContext, cancellationToken);
        }
        catch (InvalidOperationException error)
        {
            logger.LogWarning(error, "No se pudo iniciar la configuración académica.");
        }
    }

    private async Task<AppConfigSnapshot> LoadAsync(
        string? application, string? environment, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(application) || string.IsNullOrWhiteSpace(environment))
        {
            logger.LogWarning("Faltan los selectores de AppConfig. Se usarán los valores por defecto.");
            return AppConfigSnapshot.Unavailable;
        }

        try
        {
            AppConfigContext configContext = services.GetRequiredService<AppConfigContext>();
            var rows = await configContext.Configurations.AsNoTracking()
                .Where(row => row.IsActive && row.Application.IsActive && row.Environment.IsActive &&
                    row.Application.ApplicationName == application && row.Environment.EnvironmentName == environment &&
                    Keys.Contains(row.ConfigurationName.ToLower()))
                .Select(row => new { row.ConfigurationName, row.ConfigurationValue })
                .ToListAsync(cancellationToken);

            var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            foreach (var row in rows)
            {
                if (values.TryAdd(row.ConfigurationName, row.ConfigurationValue)) continue;

                logger.LogWarning("AppConfig contiene claves duplicadas. Se usarán los valores por defecto.");
                return AppConfigSnapshot.Unavailable;
            }

            return new AppConfigSnapshot(new ReadOnlyDictionary<string, string?>(values), true);
        }
        catch (Exception error) when (error is DbException or InvalidOperationException or ArgumentException or TimeoutException)
        {
            logger.LogWarning("Falló la lectura de AppConfig ({ErrorType}). Se usarán los valores por defecto.",
                error.GetType().Name);
            return AppConfigSnapshot.Unavailable;
        }
    }
}
