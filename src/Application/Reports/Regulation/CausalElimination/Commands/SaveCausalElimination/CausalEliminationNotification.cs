using System.Reflection;
using System.Text;
using Application.Common.Interfaces;

namespace Application.Reports.Regulation.CausalElimination.Commands.SaveCausalElimination;

/// <summary>
/// Notificación al alumno confirmado con causal de eliminación. Usa la plantilla
/// y las imágenes del legacy, incrustadas como recursos del assembly.
/// </summary>
internal static class CausalEliminationNotification
{
    public const string Subject = "IMPORTANTE – Situación Académica En Causal de Eliminación";
    public const string StudentPortalUrl = "https://registrocurricular.fen.uchile.cl/";

    private static readonly Lazy<string> TemplateHtml = new(() =>
        Resource("NotificacionCausalEliminacion.html") ?? SimpleTemplate);

    private static readonly Lazy<byte[]?> Logo = new(() => ResourceBytes("logo-fen-white.png"));
    private static readonly Lazy<byte[]?> Footer = new(() => ResourceBytes("acreditaciones_gris.png"));

    public static string Body(string greeting, string name, IReadOnlyList<string> causals)
    {
        var html = new StringBuilder(TemplateHtml.Value);
        html.Replace("{{SALUDO}}", Escape(greeting));
        html.Replace("{{NOMBRE_ALUMNO}}", Escape(name));
        html.Replace("{{CAUSALES}}", BuildList(causals));
        return html.ToString();
    }

    public static IReadOnlyList<EmailAttachment> Attachments()
    {
        var items = new List<EmailAttachment>();
        if (Logo.Value is { Length: > 0 } logo)
            items.Add(new EmailAttachment("logo-fen-white.png", "image/png", logo, "logo-fen-white.png"));
        if (Footer.Value is { Length: > 0 } footer)
            items.Add(new EmailAttachment("acreditaciones_gris.png", "image/png", footer, "acreditaciones_gris.png"));
        return items;
    }

    private static string BuildList(IReadOnlyList<string> causals) =>
        string.Concat(causals.Select(causal =>
            "<li style=\"text-align:initial;\">" + Escape(causal) + "</li>"));

    private static string Escape(string value) =>
        value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    private static string? Resource(string suffix)
    {
        var assembly = typeof(CausalEliminationNotification).Assembly;
        var name = assembly.GetManifestResourceNames()
            .FirstOrDefault(item => item.EndsWith("." + suffix, StringComparison.Ordinal));
        if (name is null) return null;
        using var stream = assembly.GetManifestResourceStream(name);
        if (stream is null) return null;
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static byte[]? ResourceBytes(string suffix)
    {
        var assembly = typeof(CausalEliminationNotification).Assembly;
        var name = assembly.GetManifestResourceNames()
            .FirstOrDefault(item => item.EndsWith("." + suffix, StringComparison.Ordinal));
        if (name is null) return null;
        using var stream = assembly.GetManifestResourceStream(name);
        if (stream is null) return null;
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    private const string SimpleTemplate = """
        <p><strong>{{SALUDO}} {{NOMBRE_ALUMNO}}:</strong></p>
        <p>Junto con saludar, informamos que te encuentras en causal de eliminación académica por los siguientes motivos:</p>
        <ol>{{CAUSALES}}</ol>
        <p>Realiza una solicitud en <a href="https://registrocurricular.fen.uchile.cl/">Registro Curricular</a> dentro de 72 horas.</p>
        <p>Saluda atentamente,<br><strong>Secretaría de Estudios</strong></p>
        """;
}
