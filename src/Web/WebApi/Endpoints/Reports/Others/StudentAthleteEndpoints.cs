using Application.Common.Mediator;
using Application.Reports.Others.StudentAthletes.Queries.GetAcademicStudentAthletes;
using Application.Reports.Others.StudentAthletes.Queries.GetStudentAthleteFilters;
using Application.Reports.Others.StudentAthletes.Queries.GetStudentAthletes;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Others;

public sealed class StudentAthleteEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/others/student-athletes")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_STUDENT_ATHLETES)
            .WithTags("Reports/Others");

        group.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetStudentAthleteFilters(), ct))))
            .WithSummary("Períodos académicos y disciplinas deportivas");

        group.MapGet("/report", (string? period, int? disciplineId, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetStudentAthletes(period, disciplineId), ct))))
            .WithSummary("Informe de alumnos deportistas");

        group.MapGet("/export", (string? period, int? disciplineId, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetStudentAthletes(period, disciplineId), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay resultados para exportar.");

                context.Response.Headers.XContentTypeOptions = "nosniff";
                var fileName = StudentAthletesExcel.FileName(period!.Trim(), disciplineId.HasValue ? report.Discipline : null);
                return Results.File(StudentAthletesExcel.Create(report, DateTime.Now),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }))
            .WithSummary("Exportación a Excel del informe de alumnos deportistas");

        var academic = app.MapGroup("/api/reports/others/student-athletes-academic")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_STUDENT_ATHLETES_ACADEMIC)
            .WithTags("Reports/Others");

        academic.MapGet("/filters", (IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetStudentAthleteFilters(), ct))))
            .WithSummary("Períodos académicos y disciplinas deportivas");

        academic.MapGet("/report", (string? period, int? disciplineId, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () => Results.Ok(await sender.Send(new GetAcademicStudentAthletes(period, disciplineId), ct))))
            .WithSummary("Informe de alumnos deportistas con indicadores académicos");

        academic.MapGet("/export", (string? period, int? disciplineId, IRequestDispatcher sender, HttpContext context, CancellationToken ct) =>
            Execute(context, async () =>
            {
                var report = (await sender.Send(new GetAcademicStudentAthletes(period, disciplineId), ct)).Data;
                if (report.Rows.Count == 0)
                    return Results.Problem(statusCode: 400, title: "No hay resultados para exportar.");

                context.Response.Headers.XContentTypeOptions = "nosniff";
                var fileName = StudentAthletesExcel.FileName(period!.Trim(), disciplineId.HasValue ? report.Discipline : null, academic: true);
                return Results.File(StudentAthletesExcel.Create(report, DateTime.Now),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }))
            .WithSummary("Exportación a Excel de deportistas con indicadores académicos");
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
            return Results.Problem(statusCode: 503, title: "El informe de alumnos deportistas no está disponible.");
        }
    }
}
