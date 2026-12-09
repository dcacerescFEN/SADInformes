using Application.Common.Mediator;
using Application.Reports.NexoComunicacion.UndergraduateProfessors.Queries.GetUndergraduateProfessorFilters;
using Application.Reports.NexoComunicacion.UndergraduateProfessors.Queries.GetUndergraduateProfessors;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.NexoComunicacion;

public sealed class UndergraduateProfessorEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        MapReport(app, "nexocomunicacion", Permission.REPORT_VIEW_NEXOCOMUNICACION, "Reports/NexoComunicacion");
        MapReport(app, "see", Permission.REPORT_VIEW_SEE, "Reports/SEE");
    }

    private static void MapReport(IEndpointRouteBuilder app, string section, string permission, string tag)
    {
        var group = app.MapGroup($"/api/reports/{section}/undergraduate-professors")
            .RequireAuthorization(Permission.REPORT_ACCESS, permission)
            .WithTags(tag);

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetUndergraduateProfessorFilters(), ct))))
            .WithSummary("Períodos disponibles para Profesores de Pregrado");
        group.MapGet("/report", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetUndergraduateProfessors(period), ct))))
            .WithSummary("Profesores de Pregrado por período");
        group.MapGet("/export", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetUndergraduateProfessors(period), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay profesores para exportar.");

                string[] headers = ["Nombre1", "Nombre2", "Apellido1", "Apellido2", "Uname", "MailFEN",
                    "Email_Personal", "Catedra", "Cod_Seccion", "Tipo_Alumno"];
                var rows = report.Rows.Select(row => (IReadOnlyList<string?>)
                [
                    row.FirstName, row.MiddleName, row.FirstSurname, row.SecondSurname, row.Username,
                    row.InstitutionalEmail, row.PersonalEmail, row.CourseCode, row.SectionCode, row.StudentType,
                ]);
                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(TextWorkbook.Create("Profesores de Pregrado", headers, rows),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Listado.xlsx");
            }))
            .WithSummary("Exportación a Excel de Profesores de Pregrado");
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
            return Results.Problem(statusCode: 503, title: "El listado de profesores no está disponible.");
        }
    }
}
