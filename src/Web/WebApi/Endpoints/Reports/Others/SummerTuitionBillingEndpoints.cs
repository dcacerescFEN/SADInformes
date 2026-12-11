using Application.Common.Mediator;
using Application.Reports.Others.SummerTuitionBilling.Queries.GetSummerTuitionBilling;
using Application.Reports.Others.SummerTuitionBilling.Queries.GetSummerTuitionBillingPeriods;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Others;

public sealed class SummerTuitionBillingEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/others/summer-tuition-billing")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_OTHER, Permission.REPORT_VIEW_SUMMER_TUITION_BILLING)
            .WithTags("Reports/Others");

        group.MapGet("/periods", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetSummerTuitionBillingPeriods(), ct))))
            .WithSummary("Períodos disponibles para facturación de arancel de verano");

        group.MapGet("/report", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetSummerTuitionBilling(period), ct))))
            .WithSummary("Facturación de arancel de verano");

        group.MapGet("/export", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetSummerTuitionBilling(period), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay resultados para exportar.");

                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(SummerTuitionBillingExcel.Create(report.Rows),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Facturación Verano {report.Period}.xlsx");
            }))
            .WithSummary("Exportación a Excel de la facturación de arancel de verano");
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
            return Results.Problem(statusCode: 503, title: "El informe de facturación de arancel de verano no está disponible.");
        }
    }
}
