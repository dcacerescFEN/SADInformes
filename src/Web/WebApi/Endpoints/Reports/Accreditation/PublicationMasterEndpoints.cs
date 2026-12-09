using Application.Common.Mediator;
using Application.Reports.Accreditation.PublicationMaster.Common;
using Application.Reports.Accreditation.PublicationMaster.Queries.GetPublicationDocument;
using Application.Reports.Accreditation.PublicationMaster.Queries.GetPublicationMaster;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Accreditation;

public sealed class PublicationMasterEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/accreditation/publication-master")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_ACCREDITATION)
            .WithTags("Reports/Accreditation");

        group.MapGet("/report", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetPublicationMaster(), ct))))
            .WithSummary("Maestro de Publicaciones");
        group.MapGet("/export", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetPublicationMaster(), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay publicaciones para exportar.");

                string[] headers = ["Título", "Journal", "Año", "Autores", "Detalle", "PIC", "STICS", "Forthcoming", "Archivo"];
                var rows = report.Rows.Select(row => (IReadOnlyList<string?>)
                [
                    row.Title, row.Journal, row.Year, row.Authors, row.Detail, row.Pic, row.Stics,
                    row.Forthcoming switch { true => "Sí", false => "No", null => "" },
                    row.HasDocument switch { true => "Con archivo", false => "Sin archivo", null => "Sin verificar" },
                ]);
                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(TextWorkbook.Create("Maestro de Publicaciones", headers, rows),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "maestro_publicaciones.xlsx");
            }))
            .WithSummary("Exportación del maestro a Excel");
        group.MapGet("/{id:int}/document", (int id, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var stream = await sender.Send(new GetPublicationDocument(id), ct);
                if (stream is null)
                    return Results.NotFound();

                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(stream, "application/pdf", PublicationDocumentRules.FileName(id));
            }))
            .WithSummary("Descarga del PDF de una publicación aceptada");
    }

    private static async Task<IResult> Execute(HttpContext context, Func<Task<IResult>> report)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return await report(); }
        catch (Exception error) when (error is SqlException or InvalidOperationException or TimeoutException
            or IOException or UnauthorizedAccessException or ArgumentException)
        {
            return Results.Problem(statusCode: 503, title: "No se pudo acceder al maestro de publicaciones o a sus archivos.");
        }
    }
}
