using Application.Common.Mediator;
using Application.Reports.Others.PendingGrades.Queries.GetPendingGrades;
using Application.Reports.Others.PendingGrades.Queries.GetPendingGradesFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;

namespace WebApi.Endpoints.Reports.Others;

public sealed class PendingGradesEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/others/pending-grades")
            .RequireAuthorization(
                Permission.REPORT_ACCESS,
                Permission.REPORT_VIEW_OTHER,
                Permission.REPORT_VIEW_PENDING_GRADES)
            .WithTags("Reports/Others");
        group.MapGet("/filters", GetFilters).WithSummary("Períodos y ejecutivos para detectar notas pendientes");
        group.MapGet("/report", GetReport).WithSummary("Alumnos con notas pendientes por período y ejecutivo");
    }

    private static async Task<IResult> GetFilters(
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(new GetPendingGradesFilters(), cancellationToken));
        }
        catch (Exception error) when (IsUnavailable(error))
        {
            return Unavailable();
        }
    }

    private static async Task<IResult> GetReport(
        string? period, string? executive,
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(new GetPendingGrades(period, executive), cancellationToken));
        }
        catch (ArgumentException error)
        {
            return Results.Problem(statusCode: 400, title: error.Message);
        }
        catch (Exception error) when (IsUnavailable(error))
        {
            return Unavailable();
        }
    }

    private static bool IsUnavailable(Exception error) =>
        error is SqlException or InvalidOperationException or TimeoutException;

    private static IResult Unavailable() =>
        Results.Problem(statusCode: 503, title: "El informe no está disponible.");
}
