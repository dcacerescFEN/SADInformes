using Application.Common.Mediator;
using Application.Reports.Others.GraduateSurveyTeachers.Queries.GetGraduateSurveyTeacherFilters;
using Application.Reports.Others.GraduateSurveyTeachers.Queries.GetGraduateSurveyTeachers;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;

namespace WebApi.Endpoints.Reports.Others;

public sealed class GraduateSurveyTeacherEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/others/graduate-survey-teachers")
            .RequireAuthorization(
                Permission.REPORT_ACCESS, Permission.REPORT_VIEW_OTHER, Permission.REPORT_VIEW_GRADUATE_SURVEY_TEACHERS)
            .WithTags("Reports/Others");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetGraduateSurveyTeacherFilters(), sender, context, ct))
            .WithSummary("Carreras y períodos de las estadísticas de profesores");
        group.MapGet("/report", (string? career, string? from, string? to, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetGraduateSurveyTeachers(career, from, to), sender, context, ct))
            .WithSummary("Muestra y menciones de profesores por período");
    }

    private static async Task<IResult> Execute<T>(
        IRequest<T> request, IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(request, cancellationToken));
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
