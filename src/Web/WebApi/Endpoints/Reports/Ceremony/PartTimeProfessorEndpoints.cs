using Application.Common.Mediator;
using Application.Reports.Ceremony.PartTimeProfessors.Queries.GetPartTimeProfessors;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Ceremony;

public sealed class PartTimeProfessorEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/ceremony/part-time-professors")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_CEREMONY)
            .WithTags("Reports/Ceremony");
        group.MapGet("/report", Report).WithSummary("Profesores part-time");
        group.MapGet("/export", Export).WithSummary("Profesores part-time en Excel");
    }

    private static async Task<IResult> Report(
        IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetPartTimeProfessors(), ct)); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Export(
        IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            var report = await sender.Send(new GetPartTimeProfessors(), ct);
            var file = TextWorkbook.Create("Profesores Part-Time",
                ["Rut", "Nombre", "Uname", "Mail Fen", "Mail Personal"],
                report.Data.Select(row => (IReadOnlyList<string?>)
                    [row.Rut, row.Name, row.Username, row.MailFen, row.MailPersonal]));
            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Docentes_PartTime.xlsx");
        }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static bool IsUnavailable(Exception error) =>
        error is SqlException or InvalidOperationException or TimeoutException;

    private static IResult Unavailable() =>
        Results.Problem(statusCode: 503, title: "El informe no está disponible.");
}
