namespace Infrastructure.Configuration;

public sealed class PublicationDocumentSettings
{
    internal const string ConfigurationKey = "Directory";

    public string? Directory { get; private set; }

    internal void Configure(AppConfigSnapshot source)
    {
        var value = source.GetValue(ConfigurationKey);
        Directory = string.IsNullOrWhiteSpace(value) ? @"\\fendevweb001\Uploads\Sad\Publicaciones" : value.Trim();
    }
}
