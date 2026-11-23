using System.Globalization;
using Application.Common.Mediator;
using Application.Reports.Regulation.CausalAudit.Queries.GetCausalAudit;
using Application.Reports.Regulation.CausalAudit.Queries.GetCausalAuditFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Regulation;

public sealed class CausalAuditEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/regulation/causal-elimination-audit")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_REGULATION)
            .WithTags("Reports/Regulation");
        group.MapGet("/filters", GetFilters)
            .WithSummary("Filtros de la auditoría causal de eliminación");
        group.MapGet("/report", GetReport)
            .WithSummary("Auditoría causal de eliminación");
        group.MapGet("/export", Export)
            .WithSummary("Auditoría causal de eliminación en Excel");
    }

    private static async Task<IResult> GetFilters(
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetCausalAuditFilters(), cancellationToken)); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> GetReport(
        string? period, string? career, string? state,
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(
                new GetCausalAudit(period, career, state), cancellationToken));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Export(
        string? period, string? career, string? state,
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            var report = await sender.Send(
                new GetCausalAudit(period, career, state), cancellationToken);
            if (report.Data.Rows.Length == 0) return Invalid("Sin datos.");
            byte[] file;
            try { file = CausalAuditExcel.Create(report.Data.Rows); }
            catch (Exception error) when (error is ArgumentException or System.Xml.XmlException)
            { return Unavailable(); }
            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                FileName(report.Data.Period));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static string FileName(string period) =>
        "auditoria_causal_eliminacion_" +
        (period.Length > 0 ? period : DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)) +
        ".xlsx";

    private static bool IsUnavailable(Exception error) =>
        error is SqlException or InvalidOperationException or TimeoutException;
    private static IResult Invalid(string message) => Results.Problem(statusCode: 400, title: message);
    private static IResult Unavailable() => Results.Problem(statusCode: 503, title: "El informe no está disponible.");
}
