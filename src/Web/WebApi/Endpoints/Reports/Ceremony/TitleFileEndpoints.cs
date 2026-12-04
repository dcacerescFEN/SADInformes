using Application.Common.Mediator;
using Application.Reports.Ceremony.LicenseFiles.Queries.GetLicenseFileFilters;
using Application.Reports.Ceremony.TitleFiles.Queries.GetTitleFiles;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Ceremony;

public sealed class TitleFileEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/ceremony/title-files")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_CEREMONY)
            .WithTags("Reports/Ceremony");
        group.MapGet("/filters", Filters).WithSummary("Filtros del flujo de título");
        group.MapGet("/report", Report).WithSummary("Flujo de expedientes de título");
        group.MapGet("/export", Export).WithSummary("Flujo de título en Excel");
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
                new GetTitleFiles(option, career, mention, period), ct));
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
            var report = await sender.Send(new GetTitleFiles(option, career, mention, period), ct);
            var data = report.Data;
            var includeOpening = data.Option >= 2;
            var includeResolution = data.Option == 3;
            var headers = new List<string>
            {
                "Código", "Rut", "Nombre", "Tipo Alumno", "Decreto", "Mención",
                "Mail Fen", "Mail Personal", "Teléfono", "Detección Título",
                "Promoción Cursos", "Nota", "Promoción Título", "Solicitud Apertura",
            };
            if (includeOpening) headers.Add("Apertura Expediente");
            if (includeResolution)
            {
                headers.Add("Resolución");
                headers.Add("Ceremonia");
                headers.Add("Estado Ceremonia");
            }
            var rows = data.Rows.Select(row =>
            {
                var values = new List<string?>
                {
                    row.StudentCode, row.Rut, row.Name, row.StudentType, row.Decree,
                    row.Mention, row.MailFen, row.MailPersonal, row.Phone,
                    row.DetectionDate, row.CoursePromotion, row.Note, row.TitlePromotion,
                    row.OpeningRequestDate,
                };
                if (includeOpening) values.Add(row.OpeningDate);
                if (includeResolution)
                {
                    values.Add(row.ResolutionDate);
                    values.Add(row.CeremonyPeriod);
                    values.Add(row.CeremonyState);
                }
                return (IReadOnlyList<string?>)values;
            });
            var file = TextWorkbook.Create("Título", headers, rows);
            context.Response.Headers.XContentTypeOptions = "nosniff";
            var name = data.Option switch
            {
                1 => "Abrir Expediente Titulo",
                2 => "Expedientes Titulo en Proceso",
                _ => "Titulados",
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
