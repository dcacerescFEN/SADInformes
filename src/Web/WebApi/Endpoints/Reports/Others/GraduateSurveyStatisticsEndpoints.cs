using Application.Common.Mediator;
using Application.Reports.Others.GraduateSurveyStatistics.Queries.GetGraduateSurveyFilters;
using Application.Reports.Others.GraduateSurveyStatistics.Queries.GetGraduateSurveySample;
using Application.Reports.Others.GraduateSurveyStatistics.Queries.GetGraduateSurveySection;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;

namespace WebApi.Endpoints.Reports.Others;

public sealed class GraduateSurveyStatisticsEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/others/graduate-survey-statistics")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_OTHER, Permission.REPORT_VIEW_GRADUATE_SURVEY_STATISTICS)
            .WithTags("Reports/Others");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetGraduateSurveyFilters(), sender, context, ct))
            .WithSummary("Períodos, carreras y secciones de la encuesta de egresados");
        group.MapGet("/sample", (string? period, string? career, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetGraduateSurveySample(period, career), sender, context, ct))
            .WithSummary("Muestra, encuestas incompletas y contestadas");
        group.MapGet("/sections/{section}", (string section, string? period, string? career, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetGraduateSurveySection(section, period, career), sender, context, ct))
            .WithSummary("Resultados de una sección de la encuesta de egresados");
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
