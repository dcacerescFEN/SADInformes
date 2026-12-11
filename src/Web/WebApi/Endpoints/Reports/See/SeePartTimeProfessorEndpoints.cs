using Application.Common.Mediator;
using Application.Reports.See.PartTimeProfessors.Queries.GetPartTimeProfessorFilters;
using Application.Reports.See.PartTimeProfessors.Queries.GetPartTimeProfessors;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.See;

public sealed class SeePartTimeProfessorEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/see/part-time-professors")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_SEE)
            .WithTags("Reports/SEE");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetPartTimeProfessorFilters(), ct))))
            .WithSummary("Períodos de pregrado para Profesores Part Time");

        group.MapGet("/report", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetPartTimeProfessors(period), ct))))
            .WithSummary("Profesores Part Time por período de pregrado");

        group.MapGet("/export", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetPartTimeProfessors(period), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay profesores para exportar.");

                string[] headers = ["Cod_Persona", "Nombre1", "Nombre2", "Apellido1", "Apellido2", "MailFEN", "MailPersonal"];
                var rows = report.Rows.Select(row => new string?[]
                {
                    row.PersonCode, row.FirstName, row.MiddleName, row.FirstLastName,
                    row.SecondLastName, row.FenEmail, row.PersonalEmail,
                });
                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(TextWorkbook.Create("Profesores Part Time", headers, rows),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"ProfesoresPartTime-{report.Period}.xlsx");
            }))
            .WithSummary("Exportación a Excel de Profesores Part Time");
    }

    private static async Task<IResult> Execute(HttpContext context, Func<Task<IResult>> action)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return await action(); }
        catch (ArgumentException error)
        {
            return Results.Problem(statusCode: 400, title: error.Message);
        }
        catch (Exception error) when (error is SqlException or InvalidOperationException or TimeoutException)
        {
            return Results.Problem(statusCode: 503, title: "El informe de Profesores Part Time no está disponible.");
        }
    }
}
