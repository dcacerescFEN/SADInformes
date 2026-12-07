using Application.Common.Mediator;
using Application.Reports.TeachingManagement.TeachingLoad.Queries.GetTeachingLoad;
using Application.Reports.TeachingManagement.TeachingLoad.Queries.GetTeachingLoadFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.TeachingManagement;

public sealed class TeachingLoadEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/teaching-management/teaching-load")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_TEACHING_MANAGEMENT)
            .WithTags("Reports/TeachingManagement");
        group.MapGet("/filters", GetFilters).WithSummary("Filtros de Profesores Cargas Docentes");
        group.MapGet("/report", GetReport).WithSummary("Profesores Cargas Docentes");
        group.MapGet("/export", Export).WithSummary("Profesores Cargas Docentes en Excel");
    }

    private static async Task<IResult> GetFilters(
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetTeachingLoadFilters(), cancellationToken)); }
        catch (UnauthorizedAccessException) { return Results.Forbid(); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> GetReport(
        string? from, string? to, string? department, int? hours, string? ranks,
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetTeachingLoad(from, to, department, hours, ranks), cancellationToken)); }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (UnauthorizedAccessException) { return Results.Forbid(); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Export(
        string? from, string? to, string? department, int? hours, string? ranks,
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            var result = await sender.Send(new GetTeachingLoad(from, to, department, hours, ranks), cancellationToken);
            if (result.Data.Rows.Length == 0) return Invalid("Sin datos.");

            byte[] file;
            try { file = TeachingLoadExcel.Create(result.Data.Rows); }
            catch (Exception error) when (error is ArgumentException or System.Xml.XmlException) { return Unavailable(); }

            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Docentes_Cargas_Academicas_{from?.Trim()}_{to?.Trim()}.xlsx");
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (UnauthorizedAccessException) { return Results.Forbid(); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static bool IsUnavailable(Exception error) =>
        error is SqlException or InvalidOperationException or TimeoutException;

    private static IResult Invalid(string message) => Results.Problem(statusCode: 400, title: message);
    private static IResult Unavailable() => Results.Problem(statusCode: 503, title: "El informe no está disponible.");
}
