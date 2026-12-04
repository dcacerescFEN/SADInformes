using System.Globalization;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;

namespace Application.Reports.Ceremony.LicenseFiles.Queries.GetLicenseFiles;

public sealed record GetLicenseFiles(int? Option, string? Career, string? Mention, string? Period)
    : IRequest<ApiResponse<LicenseFileReportDTO>>;

public sealed class GetLicenseFilesHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetLicenseFiles, ApiResponse<LicenseFileReportDTO>>
{
    public async Task<ApiResponse<LicenseFileReportDTO>> Handle(
        GetLicenseFiles request, CancellationToken cancellationToken)
    {
        var option = request.Option is 1 or 2 or 3 ? request.Option.Value
            : throw new ArgumentException("La opción del flujo no es válida.");
        var career = (request.Career ?? "").Trim().ToUpperInvariant();
        if (career is not ("TODAS" or "IC" or "IICG" or "CA"))
            throw new ArgumentException("La carrera no es válida.");
        var mention = (request.Mention ?? "TODAS").Trim().ToUpperInvariant();
        if (mention is not ("TODAS" or "MA" or "ME" or "NA"))
            throw new ArgumentException("La mención no es válida.");
        var period = (request.Period ?? "").Trim();
        if (period.Length == 0 || period.Length > 10)
            throw new ArgumentException("El período no es válido.");
        var dbPeriod = period == "99999" ? "TODOS" : period;
        var rows = (await procedures.SpRec_EstadosLicenciaturaAsync(
                career, option, mention, dbPeriod, cancellationToken: cancellationToken) ?? [])
            .Select(row => new LicenseFileRowDTO(
                (row.Cod_Alumno ?? "").Trim(), (row.Cod_Persona ?? "").Trim(),
                (row.Nombre ?? "").Trim(), (row.Tipo_Alumno ?? "").Trim(),
                (row.Decreto ?? "").Trim(), (row.Cod_Mencion ?? "").Trim(),
                (row.MailFEN ?? "").Trim(), (row.CorreoPersonal ?? "").Trim(),
                (row.Telefono ?? "").Trim(), Date(row.FechaDeteccion),
                (row.Promocion ?? "").Trim(), row.Nota?.ToString(CultureInfo.InvariantCulture) ?? "",
                Date(row.FechaSolicitudApertura), Date(row.FechaAperturaExpediente),
                Date(row.FechaResolucion)))
            .ToArray();
        return responses.Success(new LicenseFileReportDTO(
            option, career, mention, period, rows));
    }

    private static string Date(DateTime? value) =>
        value?.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture) ?? "";
}
