using System.Globalization;
using Application.Common.Mediator;
using Application.Reports.Accreditation.DepartmentFacultyProduction.Queries.GetDepartmentFacultyProduction;
using Application.Reports.Accreditation.DepartmentFacultyProduction.Queries.GetDepartmentFacultyProductionFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Accreditation;

public sealed class DepartmentFacultyProductionEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/accreditation/department-faculty-production")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_ACCREDITATION)
            .WithTags("Reports/Accreditation");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetDepartmentFacultyProductionFilters(), ct))))
            .WithSummary("Años y departamentos disponibles para la tabla 2.3");

        group.MapGet("/report", (string? from, string? to, string? department, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetDepartmentFacultyProduction(from, to, department), ct))))
            .WithSummary("Producción académica por año y departamento");

        group.MapGet("/export", (string? from, string? to, string? department, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetDepartmentFacultyProduction(from, to, department), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay datos para exportar.");

                string[] headers = ["Año", .. report.Metrics];
                var rows = report.Rows.Select(row => (IReadOnlyList<string?>)
                    [row.Year, .. row.Values.Select(value => value.ToString(CultureInfo.InvariantCulture))]);
                string[] total = ["Total", .. report.Totals.Select(value => value.ToString(CultureInfo.InvariantCulture))];
                var workbook = TextWorkbook.Create("Tabla 2.3", headers, rows.Append(total), writeIntegers: true);
                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(workbook, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"resumen_departamento_{from}_{to}.xlsx");
            }))
            .WithSummary("Exportación de la tabla 2.3 a Excel");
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
