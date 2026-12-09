using Application.Common.Mediator;
using Application.Reports.Others.AcademicLoadAudit.Queries.GetAcademicLoadAudit;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;

namespace WebApi.Endpoints.Reports.Others;

public sealed class AcademicLoadAuditEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/reports/others/academic-load-audit")
            .RequireAuthorization(
                Permission.REPORT_ACCESS, Permission.REPORT_VIEW_OTHER, Permission.REPORT_VIEW_ACADEMIC_LOAD_AUDIT)
            .WithTags("Reports/Others")
            .MapGet("/report", Report)
            .WithSummary("Historial de cambios de carga académica por cátedra, profesor y usuario");
    }

    private static async Task<IResult> Report(
        string? course, string? professor, string? username, IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(new GetAcademicLoadAudit(course, professor, username), ct));
        }
        catch (ArgumentException error)
        {
            return Results.Problem(statusCode: 400, title: error.Message);
        }
        catch (Exception error) when (error is SqlException or InvalidOperationException or TimeoutException)
        {
            return Results.Problem(statusCode: 503, title: "El informe no está disponible.");
        }
    }
}
