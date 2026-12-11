using System.Collections.ObjectModel;
using Application.Navigation;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Configuration;

public sealed class SiteSettings
{
    internal static IEnumerable<string> Keys =>
        SiteMenuFields.Names.Concat(SiteMenuFields.LegacyAliases.Values).Append("StatusSite");

    private static readonly IReadOnlyDictionary<string, string> Defaults = new Dictionary<string, string>
    {
        ["StudentsMenuUrl"] = "https://sadalumnos-dev.fen.uchile.cl",
        ["TeachersMenuUrl"] = "https://sadprofesores-dev.fen.uchile.cl",
        ["CoursesMenuUrl"] = "https://sadcursos-dev.fen.uchile.cl",
        ["ExamsMenuUrl"] = "https://sadexamenes-dev.fen.uchile.cl",
        ["ActivitiesMenuUrl"] = "https://sadactividades-dev.fen.uchile.cl",
        ["AssistantsMenuUrl"] = "https://sadayudantes-dev.fen.uchile.cl",
        ["ProcessesMenuUrl"] = "https://sadprocesos-dev.fen.uchile.cl",
        ["ReportsMenuUrl"] = "https://sadinformes-dev.fen.uchile.cl",
        ["AdministrationMenuUrl"] = "https://sadadministracion-dev.fen.uchile.cl",
        ["StudentsMenuClientId"] = "SADAlumnos",
        ["TeachersMenuClientId"] = "SADProfesores",
        ["CoursesMenuClientId"] = "SADCursos",
        ["ExamsMenuClientId"] = "SADExamenes",
        ["ActivitiesMenuClientId"] = "SADActividades",
        ["AssistantsMenuClientId"] = "SADAyudantes",
        ["ProcessesMenuClientId"] = "SADProcesos",
        ["ReportsMenuClientId"] = "SADInformes",
        ["AdministrationMenuClientId"] = "SADAdministracion",
    };

    private sealed record Settings(string StatusSite, string ApplicationName,
        string EnvironmentName, IReadOnlyDictionary<string, string?> Menu);
    private Settings? _settings;
    private Settings Current => Volatile.Read(ref _settings)
        ?? throw new InvalidOperationException("La configuración operativa del sitio no fue inicializada.");

    public string StatusSite => Current.StatusSite;
    public string ApplicationName => Current.ApplicationName;
    public string EnvironmentName => Current.EnvironmentName;
    public IReadOnlyDictionary<string, string?> Menu => Current.Menu;

    internal void Configure(AppConfigSnapshot source, string? application, string? environment, ILogger logger)
    {
        string? ConfiguredValue(string key)
        {
            if (source.Values.TryGetValue(key, out var value)) return value;
            return SiteMenuFields.LegacyAliases.TryGetValue(key, out var alias)
                ? source.Values.GetValueOrDefault(alias)
                : null;
        }

        var invalidKey = SiteMenuFields.Names.Where(name => name.EndsWith("Url", StringComparison.Ordinal))
            .Append("StatusSite")
            .FirstOrDefault(key => ConfiguredValue(key) is string value && string.IsNullOrWhiteSpace(value));
        if (invalidKey is not null)
        {
            logger.LogWarning("La configuración obligatoria de navegación {Key} está vacía.", invalidKey);
            return;
        }

        var menu = SiteMenuFields.Names.ToDictionary(
            name => char.ToLowerInvariant(name[0]) + name[1..],
            name => (string?)(name.EndsWith("Url", StringComparison.Ordinal)
                ? (ConfiguredValue(name) ?? Defaults[name]).Trim()
                : ConfiguredValue(name) ?? Defaults[name]));
        var statusSite = (ConfiguredValue("StatusSite") ?? "1").Trim();
        var applicationName = string.IsNullOrWhiteSpace(application) ? "SADInformes" : application;
        var environmentName = string.IsNullOrWhiteSpace(environment) ? "DEV" : environment;
        var candidate = new Settings(statusSite, applicationName, environmentName,
            new ReadOnlyDictionary<string, string?>(menu));
        if (Interlocked.CompareExchange(ref _settings, candidate, null) is not null)
            throw new InvalidOperationException("La configuración operativa del sitio ya ha sido inicializada.");
    }
}
