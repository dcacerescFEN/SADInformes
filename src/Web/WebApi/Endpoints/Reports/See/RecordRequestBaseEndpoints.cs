using Application.Common.Mediator;
using Application.Reports.See.RecordRequestBase.Queries.GetRecordRequestBase;
using Application.Reports.See.RecordRequestBase.Queries.GetRecordRequestBaseFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.See;

public sealed class RecordRequestBaseEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/see/record-request-base")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_SEE)
            .WithTags("Reports/SEE");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetRecordRequestBaseFilters(), ct))))
            .WithSummary("Períodos de pregrado para el listado base de solicitud de actas");
        group.MapGet("/report", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetRecordRequestBase(period), ct))))
            .WithSummary("Listado base de solicitud de actas por período");
        group.MapGet("/export", (string? period, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetRecordRequestBase(period), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay actas para exportar.");

                string[] headers = ["Periodo", "Nom_Catedra", "Cod_Catedra", "Cod_Seccion", "FechaExamen",
                    "FechaExamenManual", "FechaTope", "Cantidad", "Pendientes", "Nombre", "CorreoFen", "CorreoPersonal"];
                var rows = report.Rows.Select(row => (IReadOnlyList<object?>)
                [
                    row.Period, row.CourseName, row.CourseCode, row.SectionCode, row.ExamDate, row.ManualExamDate,
                    row.Deadline, row.EnrollmentCount, row.PendingCount, row.Professor, row.InstitutionalEmail, row.PersonalEmail,
                ]);
                context.Response.Headers.XContentTypeOptions = "nosniff";
                return Results.File(TextWorkbook.CreateWithNumbers("Solicitud de Actas", headers, rows),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Listado.xlsx");
            }))
            .WithSummary("Exportación a Excel del listado base de solicitud de actas");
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
            return Results.Problem(statusCode: 503, title: "El listado base de solicitud de actas no está disponible.");
        }
    }
}
