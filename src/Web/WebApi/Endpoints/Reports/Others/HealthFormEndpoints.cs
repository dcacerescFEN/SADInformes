using Application.Common.Mediator;
using Application.Reports.Others.HealthForm.Queries.GetHealthForm;
using Application.Reports.Others.HealthForm.Queries.GetHealthFormPeriods;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Others;

public sealed class HealthFormEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/others/health-form")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_OTHER, Permission.REPORT_VIEW_HEALTH_FORM)
            .WithTags("Reports/Others");

        group.MapGet("/periods", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetHealthFormPeriods(), ct))))
            .WithSummary("Períodos de ingreso para filtrar el formulario de salud");

        group.MapGet("/report", (int? filter, string? entryPeriod, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetHealthForm(filter ?? 0, entryPeriod), ct))))
            .WithSummary("Resultados del formulario de salud");

        group.MapGet("/export", (int? filter, string? entryPeriod, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetHealthForm(filter ?? 0, entryPeriod), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay resultados para exportar.");

                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(HealthFormExcel.Create(report.Rows),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ReporteSalud.xlsx");
            }))
            .WithSummary("Exportación a Excel del formulario de salud");
    }

    private static async Task<IResult> Execute(HttpContext context, Func<Task<IResult>> action)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return await action(); }
        catch (ArgumentException error)
        {
            return Results.Problem(statusCode: 400, title: error.Message);
        }
        catch (Exception error) when (error is SqlException or InvalidOperationException or TimeoutException)
        {
            return Results.Problem(statusCode: 503, title: "El reporte de salud no está disponible.");
        }
    }
}
