using Application.Common.Mediator;
using Application.Reports.Accreditation.AuthorPublications.Queries.GetAuthorPublications;
using Application.Reports.Accreditation.DepartmentPublications.Queries.GetDepartmentPublicationYears;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Accreditation;

public sealed class AuthorPublicationsEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/accreditation/author-publications")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_ACCREDITATION)
            .WithTags("Reports/Accreditation");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetDepartmentPublicationYears(), ct))))
            .WithSummary("Años disponibles para las publicaciones por autor");
        group.MapGet("/report", (string? from, string? to, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetAuthorPublications(from, to), ct))))
            .WithSummary("Recuentos y publicaciones ajustadas por número de autores");
        group.MapGet("/export", (string? from, string? to, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetAuthorPublications(from, to), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay publicaciones para exportar.");

                string[] headers = ["Nombre", .. report.Metrics.SelectMany(name => new[] { name, $"{name} (corregido)" })];
                var rows = report.Rows.Select(row => ExportRow(row.Name, row.Values));
                var workbook = TextWorkbook.CreateWithNumbers("Publicaciones por autor", headers,
                    rows.Append(ExportRow($"Docentes: {report.Rows.Count}", report.Totals)));
                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(workbook, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"publicaciones_autor_{from}_{to}.xlsx");
            }))
            .WithSummary("Exportación de publicaciones por autor a Excel");
    }

    private static IReadOnlyList<object?> ExportRow(string? name, IReadOnlyList<AuthorPublicationMetricDTO> values) =>
        [name, .. values.SelectMany(value => new object[] { value.Count, value.Weighted })];

    private static async Task<IResult> Execute(HttpContext context, Func<Task<IResult>> report)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return await report(); }
        catch (ArgumentException error) { return Results.Problem(statusCode: 400, title: error.Message); }
        catch (Exception error) when (error is SqlException or InvalidOperationException or TimeoutException)
        {
            return Results.Problem(statusCode: 503, title: "El informe no está disponible.");
        }
    }
}
