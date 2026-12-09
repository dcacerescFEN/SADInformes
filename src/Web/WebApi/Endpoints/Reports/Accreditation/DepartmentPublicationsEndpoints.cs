using System.Globalization;
using Application.Common.Mediator;
using Application.Reports.Accreditation.DepartmentPublications.Queries.GetDepartmentPublicationYears;
using Application.Reports.Accreditation.DepartmentPublications.Queries.GetDepartmentPublications;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Accreditation;

public sealed class DepartmentPublicationsEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/accreditation/department-publications")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_ACCREDITATION, Permission.REPORT_VIEW_DEPARTMENT_PUBLICATIONS)
            .WithTags("Reports/Accreditation");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetDepartmentPublicationYears(), ct))))
            .WithSummary("Años disponibles para el resumen de publicaciones");
        group.MapGet("/report", (string? from, string? to, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetDepartmentPublications(from, to), ct))))
            .WithSummary("Resumen de publicaciones por departamento");
        group.MapGet("/export", (string? from, string? to, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetDepartmentPublications(from, to), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay publicaciones para exportar.");

                string[] headers = ["Año", .. report.Departments.SelectMany(department =>
                    report.Metrics.Select(metric => $"{department} · {metric}"))];
                var rows = report.Rows.Select(row => (IReadOnlyList<string?>)
                    [row.Year, .. row.Values.Select(value => value.ToString(CultureInfo.InvariantCulture))]);
                string[] total = ["Total", .. report.Totals.Select(value => value.ToString(CultureInfo.InvariantCulture))];
                var workbook = TextWorkbook.Create("Publicaciones", headers, rows.Append(total), writeIntegers: true);
                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(workbook, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"publicaciones_departamento_{from}_{to}.xlsx");
            }))
            .WithSummary("Exportación del resumen a Excel");
    }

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
