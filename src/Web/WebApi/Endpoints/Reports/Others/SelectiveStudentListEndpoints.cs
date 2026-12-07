using Application.Common.Mediator;
using Application.Reports.Others.SelectiveStudentLists.Queries.GetSelectiveStudentList;
using Application.Reports.Others.SelectiveStudentLists.Queries.GetSelectiveStudentListFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;

namespace WebApi.Endpoints.Reports.Others;

public sealed class SelectiveStudentListEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/others/selective-student-lists")
            .RequireAuthorization(
                Permission.REPORT_ACCESS, Permission.REPORT_VIEW_OTHER, Permission.REPORT_VIEW_SELECTIVE_STUDENT_LISTS)
            .WithTags("Reports/Others");

        group.MapGet("/filters", (string? studentType, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetSelectiveStudentListFilters(studentType), sender, context, ct))
            .WithSummary("Filtros y campos de las listas de alumnos selectivas");
        group.MapPost("/report", (SelectiveStudentListRequestDTO filters, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(new GetSelectiveStudentList(filters), sender, context, ct))
            .WithSummary("Lista de alumnos con los campos seleccionados");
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
