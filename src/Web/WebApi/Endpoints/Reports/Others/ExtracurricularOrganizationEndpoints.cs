using Application.Common.Mediator;
using Application.Reports.Others.ExtracurricularOrganizations.Queries.GetExtracurricularOrganizationFilters;
using Application.Reports.Others.ExtracurricularOrganizations.Queries.GetExtracurricularParticipants;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;

namespace WebApi.Endpoints.Reports.Others;

public sealed class ExtracurricularOrganizationEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/others/extracurricular-organizations")
            .RequireAuthorization(
                Permission.REPORT_ACCESS, Permission.REPORT_VIEW_OTHER, Permission.REPORT_VIEW_EXTRACURRICULAR_ORGANIZATIONS)
            .WithTags("Reports/Others");

        group.MapGet("/filters", (string? organization, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetExtracurricularOrganizationFilters(organization), sender, context, ct))
            .WithSummary("Organismos extracurriculares y períodos del organismo seleccionado");
        group.MapGet("/report", (string? organization, string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetExtracurricularParticipants(organization, period), sender, context, ct))
            .WithSummary("Alumnos participantes en organismos extracurriculares");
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
