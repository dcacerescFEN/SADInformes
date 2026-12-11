using Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Configuration;

public sealed class StudentPhotoSettings : IStudentPhotoSettings
{
    public const string ConfigurationKey = "StudentPhotoBaseUrl";
    public const string DefaultBaseUrl = "https://fotos.fen.uchile.cl/";

    private string? _baseUrl;

    public string BaseUrl => _baseUrl ?? DefaultBaseUrl;

    internal void Configure(AppConfigSnapshot source, ILogger logger)
    {
        var value = source.GetValue(ConfigurationKey);
        var configured = string.IsNullOrWhiteSpace(value) ? DefaultBaseUrl : value.Trim();
        if (!Uri.TryCreate(configured, UriKind.Absolute, out var url)
            || url.Scheme != Uri.UriSchemeHttps
            || !(url.Host.Equals("fen.uchile.cl", StringComparison.OrdinalIgnoreCase)
                || url.Host.EndsWith(".fen.uchile.cl", StringComparison.OrdinalIgnoreCase))
            || !string.IsNullOrEmpty(url.Query) || !string.IsNullOrEmpty(url.Fragment))
        {
            logger.LogWarning("La configuración de fotos no es una URL HTTPS institucional válida. Se usará la URL por defecto.");
            _baseUrl = DefaultBaseUrl;
            return;
        }
        _baseUrl = configured.TrimEnd('/') + "/";
    }
}
