using System.Globalization;
using Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommittee;
using Domain.Entities.Sad.Tables.dbo;

namespace Application.Reports.Regulation.PermanenceCommittee.Common;

/// <summary>
/// Catálogos y validación de la evaluación del Comité de Permanencia, migrados
/// desde <c>AplicacionReglamento/EvaluacionComitePermanencia.aspx</c>.
/// </summary>
internal static class PermanenceCommitteeRules
{
    public const int MaxObservation = 1000;
    public const string Approved = "APROBADA";
    public const string Denied = "DENEGADA";

    private static readonly (string Value, string Text)[] CareerCatalog =
    [
        ("", "Todas"),
        ("IC", "Ingenieria Comercial"),
        ("IICG", "Ingenieria en Informacion y Control de Gestion"),
        ("CA", "Contador Auditor"),
    ];

    private static readonly string[] ApprovedAuthorities =
        ["Comité Inglés", "Comité I", "Comité II", "Comité III"];

    private static readonly string[] DeniedAuthorities = ["Comité III"];

    public static IReadOnlyList<(string Value, string Text)> Careers => CareerCatalog;

    public static IReadOnlyList<string> Authorities(string resolution) =>
        resolution == Approved ? ApprovedAuthorities : DeniedAuthorities;

    /// <summary>El legacy envía el período vacío para consultar todos los períodos causales.</summary>
    public static string Period(string? value)
    {
        var period = value?.Trim() ?? "";
        return period.Length <= 10
            ? period
            : throw new ArgumentException("El período no es válido.");
    }

    /// <summary>El año de ingreso es el prefijo de cuatro dígitos de <c>Sem_Ingreso</c>.</summary>
    public static string EntryYear(string? value)
    {
        var year = value?.Trim() ?? "";
        return year.Length <= 4 && year.All(char.IsAsciiDigit)
            ? year
            : throw new ArgumentException("El año de ingreso no es válido.");
    }

    public static string Career(string? value) =>
        Normalize(value, CareerCatalog, "La carrera no es válida.");

    /// <summary>Nombre de la carrera para la tabla y la exportación; el código si no está en el catálogo.</summary>
    public static string CareerName(string? value)
    {
        var code = value?.Trim().ToUpperInvariant() ?? "";
        if (code.Length == 0) return "";
        return CareerCatalog.FirstOrDefault(entry => entry.Value == code).Text is { } name
            ? name
            : value?.Trim() ?? "";
    }

    public static string StudentCode(string? value)
    {
        var code = value?.Trim() ?? "";
        return code.Length is > 0 and <= 20
            ? code
            : throw new ArgumentException("El alumno no es válido.");
    }

    /// <summary>La solicitud puede venir vacía: el procedimiento la crea o la busca de oficio.</summary>
    public static string RequestCode(string? value)
    {
        var code = value?.Trim() ?? "";
        return code.Length <= 30
            ? code
            : throw new ArgumentException("La solicitud no es válida.");
    }

    public static string Resolution(string? value)
    {
        var resolution = value?.Trim().ToUpperInvariant() ?? "";
        return resolution is Approved or Denied
            ? resolution
            : throw new ArgumentException("Debe seleccionar una resolución válida.");
    }

    public static string Authority(string resolution, string? value)
    {
        var authority = value?.Trim() ?? "";
        return Authorities(resolution).Contains(authority, StringComparer.Ordinal)
            ? authority
            : throw new ArgumentException("La autoridad seleccionada no es válida para la resolución.");
    }

    public static string Observation(string? value)
    {
        var observation = value?.Trim() ?? "";
        return observation.Length <= MaxObservation
            ? observation
            : throw new ArgumentException(
                $"La observación no puede superar los {MaxObservation} caracteres.");
    }

    /// <summary>
    /// La fecha del comité viaja como <c>yyyy-MM-dd</c> y, por compatibilidad con el
    /// legacy (S6) y el frontend, también como <c>yyyyMMdd</c>.
    /// </summary>
    public static DateTime CommitteeDate(string? value)
    {
        var text = value?.Trim() ?? "";
        return DateTime.TryParseExact(
                text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            || DateTime.TryParseExact(
                text, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
            ? date.Date
            : throw new ArgumentException("La fecha del comité no es válida.");
    }

    public static string Text(string? value) => value?.Trim() ?? "";

    /// <summary>
    /// Historial de observaciones por alumno y período causal: el tooltip del legacy
    /// concatenaba la fecha, el usuario y la observación de cada registro separados
    /// por saltos de línea, en orden cronológico.
    /// </summary>
    public static Dictionary<(string StudentCode, string CausalPeriod), string> ObservationAudits(
        IEnumerable<ComitePermanenciaObservacion> observations) =>
        observations
            .GroupBy(row => (StudentCode: Text(row.CodAlumno), CausalPeriod: Text(row.PeriodoCausal)))
            .ToDictionary(group => group.Key, group => ObservationAudit(group));

    /// <summary>Tooltip del historial de un alumno y período causal.</summary>
    public static string ObservationAudit(IEnumerable<ComitePermanenciaObservacion> observations) =>
        string.Join("\n", observations
            .OrderBy(row => row.FechaGraba ?? DateTime.MinValue)
            .ThenBy(row => row.IdObservacion)
            .Select(row => string.Join("\n", new[]
            {
                AuditDate(row.FechaGraba), Text(row.UsuarioGraba), Text(row.Observacion),
            }.Where(part => part.Length > 0)))
            .Where(line => line.Length > 0));

    private static string AuditDate(DateTime? value) =>
        value?.ToString("dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture) ?? "";

    /// <summary>Valida un elemento del guardado en el orden en que el legacy reportaba los errores.</summary>
    public static SavePermanenceCommitteeItem ValidatedItem(SavePermanenceCommitteeItemDTO item)
    {
        var requestCode = RequestCode(item.CodSolicitud);
        var studentCode = StudentCode(item.CodAlumno);
        var causalPeriod = Period(item.PeriodoCausal);
        var committeeDate = CommitteeDate(item.FechaComite);
        var resolution = Resolution(item.Resolucion);
        return new SavePermanenceCommitteeItem(
            requestCode.Length > 0 ? requestCode : null,
            studentCode, causalPeriod, committeeDate, resolution,
            Authority(resolution, item.Autoridad), Observation(item.Observacion));
    }

    private static string Normalize(
        string? value, (string Value, string Text)[] catalog, string message)
    {
        var normalized = value?.Trim().ToUpperInvariant() ?? "";
        return normalized.Length == 0 || catalog.Any(entry => entry.Value == normalized)
            ? normalized
            : throw new ArgumentException(message);
    }
}

/// <summary>Elemento del guardado ya validado y normalizado.</summary>
internal sealed record SavePermanenceCommitteeItem(
    string? RequestCode,
    string StudentCode,
    string CausalPeriod,
    DateTime CommitteeDate,
    string Resolution,
    string Authority,
    string Observation);
