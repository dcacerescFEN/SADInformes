using Application.Common.Mediator;
using Application.Reports.See.PendingRecords.Queries.GetPendingRecords;
using Application.Reports.See.PendingRecords.Queries.GetPendingRecordFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.See;

public sealed class PendingRecordsEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/see/pending-records")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_SEE)
            .WithTags("Reports/SEE");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetPendingRecordFilters(), ct))))
            .WithSummary("Períodos de pregrado para el detalle de actas pendientes");
        group.MapGet("/report", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetPendingRecords(period), ct))))
            .WithSummary("Detalle cantidad de actas pendientes por período");
        group.MapGet("/export", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetPendingRecords(period), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay actas para exportar.");

                string[] headers = ["Periodo", "Cod_Catedra", "Cod_Seccion", "Nombre Catedra", "CantidadPendiente", "CantidadNoPendiente"];
                var rows = report.Rows.Select(row => (IReadOnlyList<object?>)
                [
                    row.Period, row.CourseCode, row.SectionCode, row.CourseName, row.PendingCount, row.NonPendingCount,
                ]);
                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(TextWorkbook.CreateWithNumbers("Actas pendientes", headers, rows),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Listado.xlsx");
            }))
            .WithSummary("Exportación a Excel del detalle de actas pendientes");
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
            return Results.Problem(statusCode: 503, title: "El detalle de actas pendientes no está disponible.");
        }
    }
}
