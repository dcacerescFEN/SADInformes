using Application.Common.Mediator;
using Application.Reports.Ceremony.LicenseFiles.Queries.GetLicenseFileFilters;
using Application.Reports.Ceremony.LicenseFiles.Queries.GetLicenseFiles;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Ceremony;

public sealed class LicenseFileEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/ceremony/license-files")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_CEREMONY)
            .WithTags("Reports/Ceremony");
        group.MapGet("/filters", Filters).WithSummary("Filtros del flujo de licenciatura");
        group.MapGet("/report", Report).WithSummary("Flujo de expedientes de licenciatura");
        group.MapGet("/export", Export).WithSummary("Flujo de licenciatura en Excel");
    }

    private static async Task<IResult> Filters(
        IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetLicenseFileFilters(), ct)); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Report(
        int? option, string? career, string? mention, string? period,
        IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(
                new GetLicenseFiles(option, career, mention, period), ct));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Export(
        int? option, string? career, string? mention, string? period,
        IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            var report = await sender.Send(new GetLicenseFiles(option, career, mention, period), ct);
            var data = report.Data;
            var includeOpening = data.Option >= 2;
            var includeResolution = data.Option == 3;
            var headers = new List<string>
            {
                "Código", "Rut", "Nombre", "Tipo Alumno", "Decreto", "Mención",
                "Mail Fen", "Mail Personal", "Teléfono", "Detección Licenciatura",
                "Promoción", "Nota", "Solicitud Apertura",
            };
            if (includeOpening) headers.Add("Apertura Expediente");
            if (includeResolution) headers.Add("Resolución");
            var rows = data.Rows.Select(row =>
            {
                var values = new List<string?>
                {
                    row.StudentCode, row.Rut, row.Name, row.StudentType, row.Decree,
                    row.Mention, row.MailFen, row.MailPersonal, row.Phone,
                    row.DetectionDate, row.Promotion, row.Note, row.OpeningRequestDate,
                };
                if (includeOpening) values.Add(row.OpeningDate);
                if (includeResolution) values.Add(row.ResolutionDate);
                return (IReadOnlyList<string?>)values;
            });
            var file = TextWorkbook.Create("Licenciatura", headers, rows);
            context.Response.Headers.XContentTypeOptions = "nosniff";
            var name = data.Option switch
            {
                1 => "Abrir Expediente Licenciatura",
                2 => "Expedientes Licenciatura en Proceso",
                _ => "Licenciaturas Obtenidas",
            };
            return Results.File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                name + (data.Period == "99999" ? "" : " " + data.Period) + ".xlsx");
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static bool IsUnavailable(Exception error) =>
        error is SqlException or InvalidOperationException or TimeoutException;

    private static IResult Invalid(string message) => Results.Problem(statusCode: 400, title: message);

    private static IResult Unavailable() =>
        Results.Problem(statusCode: 503, title: "El informe no está disponible.");
}
