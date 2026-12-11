using System.Globalization;
using System.Net.Mail;
using Application.Common.Settings;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Configuration;

/// <summary>Configuración SMTP con el formato de SADAlumnos.</summary>
public static class EmailSettings
{
    public static readonly string[] Keys =
    [
        "SendEmail", "EmailFrom", "EmailTo", "EmailServer", "EmailPort", TeacherAvailabilityEmailSettings.BccKey,
    ];

    private sealed record Settings(bool SendEmail, string EmailFrom, string EmailTo, string Server, int Port);

    private static readonly Settings Defaults = new(
        true, "secretariaestudios@fen.uchile.cl", "dcaceresc@fen.uchile.cl", "smtp-mailhog-dev.fen.uchile.cl", 1025);

    private static Settings? _settings;

    private static Settings Current =>
        Volatile.Read(ref _settings)
        ?? throw new InvalidOperationException("La configuración SMTP no fue inicializada.");

    public static bool SendEmail => Current.SendEmail;
    public static string EmailFrom => Current.EmailFrom;
    public static string EmailTo => Current.EmailTo;
    public static string Server => Current.Server;
    public static int Port => Current.Port;

    public static void Initialize(bool sendEmail, string emailFrom, string emailTo, string server, int port) =>
        Volatile.Write(ref _settings, new Settings(sendEmail, emailFrom, emailTo, server, port));

    internal static void Configure(AppConfigSnapshot source, ILogger logger)
    {
        Settings email;
        var isSmtpConfigured = true;
        try
        {
            email = Parse(source);
        }
        catch (InvalidOperationException error)
        {
            logger.LogWarning("{Message} El envío de correo quedó deshabilitado.", error.Message);
            email = Defaults with { SendEmail = false };
            isSmtpConfigured = false;
        }

        Volatile.Write(ref _settings, email);
        EmailDeliverySettings.Initialize(email.SendEmail, isSmtpConfigured, email.EmailTo, email.EmailFrom);
        TeacherAvailabilityEmailSettings.Initialize(source.GetValue(TeacherAvailabilityEmailSettings.BccKey));
    }

    private static Settings Parse(AppConfigSnapshot source)
    {
        if (!source.AppConfigAvailable) return Defaults;

        var sender = (source.GetValue("EmailFrom") ?? Defaults.EmailFrom).Trim();
        var recipient = (source.GetValue("EmailTo") ?? Defaults.EmailTo).Trim();
        var server = (source.GetValue("EmailServer") ?? Defaults.Server).Trim();
        var port = Defaults.Port;
        var send = source.GetValue("SendEmail")?.Trim() switch
        {
            null or "" => Defaults.SendEmail,
            "1" => true,
            "0" => false,
            string value when bool.TryParse(value, out var parsed) => parsed,
            _ => throw InvalidConfiguration("SendEmail"),
        };

        if (!MailAddress.TryCreate(sender, out _))
            throw InvalidConfiguration("EmailFrom");
        if (!MailAddress.TryCreate(recipient, out _))
            throw InvalidConfiguration("EmailTo");
        if (Uri.CheckHostName(server) == UriHostNameType.Unknown)
            throw InvalidConfiguration("EmailServer");
        if (source.GetValue("EmailPort") is string portValue &&
            (!int.TryParse(portValue.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out port) || port is < 1 or > 65535))
            throw InvalidConfiguration("EmailPort");

        return new Settings(send, sender, recipient, server, port);
    }

    private static InvalidOperationException InvalidConfiguration(string key) =>
        new($"La configuración '{key}' no es válida.");
}
