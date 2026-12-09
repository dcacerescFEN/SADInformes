namespace Infrastructure.Configuration;

public sealed class PublicationDocumentSettings
{
    public string? Directory { get; private set; }

    internal void Initialize(string directory) => Directory = directory;
}
