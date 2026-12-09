using Application.Common.Mediator;
using Application.Reports.Others.SportsTeamStudents.Queries.GetSportsTeamStudentFilters;
using Application.Reports.Others.SportsTeamStudents.Queries.GetSportsTeamStudents;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;

namespace WebApi.Endpoints.Reports.Others;

public sealed class SportsTeamStudentEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/others/sports-team-students")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_OTHER, Permission.REPORT_VIEW_SPORTS_TEAM_STUDENTS)
            .WithTags("Reports/Others");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetSportsTeamStudentFilters(), sender, context, ct))
            .WithSummary("Períodos y selecciones deportivas");
        group.MapGet("/report", (string? period, string? team, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetSportsTeamStudents(period, team), sender, context, ct))
            .WithSummary("Alumnos seleccionados deportivos");
    }

    private static async Task<IResult> Execute<T>(
        IRequest<T> request, IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(request, ct));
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
