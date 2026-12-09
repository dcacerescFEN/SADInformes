using Application.Reports.Accreditation.PublicationMaster.Common;
using Infrastructure.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public sealed class PublicationDocuments(PublicationDocumentSettings settings, ILogger<PublicationDocuments> logger)
    : IPublicationDocuments
{
    public IReadOnlySet<string>? ListFileNames(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var directory = settings.Directory;
        if (string.IsNullOrWhiteSpace(directory))
            return null;

        try
        {
            var names = new HashSet<string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
            var options = new EnumerationOptions { AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false };
            foreach (var path in Directory.EnumerateFiles(directory, "paper*.pdf", options))
            {
                cancellationToken.ThrowIfCancellationRequested();
                names.Add(Path.GetFileName(path));
            }
            return names;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
        {
            logger.LogWarning("No se pudo consultar el directorio de PDFs de publicaciones. {ErrorType}", error.GetType().Name);
            return null;
        }
    }

    public Stream? OpenPdf(int publicationId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var directory = settings.Directory;
        if (string.IsNullOrWhiteSpace(directory))
            throw new IOException("El directorio de PDFs de publicaciones no está configurado.");

        var path = Path.Combine(directory, PublicationDocumentRules.FileName(publicationId));
        try
        {
            if ((File.GetAttributes(path) & (FileAttributes.ReparsePoint | FileAttributes.Directory)) != 0)
                return null;
            return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read,
                bufferSize: 81920, FileOptions.Asynchronous | FileOptions.SequentialScan);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }
}
