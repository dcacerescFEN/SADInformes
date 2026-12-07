using Application.Common.Mediator;
using Application.Reports.TeachingManagement.ProfessorAttendance.Queries.GetProfessorAttendance;
using Application.Reports.TeachingManagement.ProfessorAttendance.Queries.GetProfessorAttendancePeriods;
using Application.Reports.TeachingManagement.ProfessorAttendance.Queries.GetProfessorAttendanceTeachers;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.TeachingManagement;

public sealed class ProfessorAttendanceEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/teaching-management/professor-attendance")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_TEACHING_MANAGEMENT)
            .WithTags("Reports/TeachingManagement");
        group.MapGet("/periods", GetPeriods).WithSummary("Períodos por escuela para Asistencia Profesor");
        group.MapGet("/teachers", GetTeachers).WithSummary("Profesores por período");
        group.MapGet("/report", GetReport).WithSummary("Asistencia Profesor");
        group.MapGet("/export", Export).WithSummary("Asistencia Profesor en Excel");
    }

    private static async Task<IResult> GetPeriods(
        string? school, IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetProfessorAttendancePeriods(school), cancellationToken)); }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> GetTeachers(
        string? period, IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetProfessorAttendanceTeachers(period), cancellationToken)); }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> GetReport(
        string? from, string? to, string? teacher, string? school,
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetProfessorAttendance(from, to, teacher, school), cancellationToken)); }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Export(
        string? from, string? to, string? teacher, string? school,
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            var report = await sender.Send(new GetProfessorAttendance(from, to, teacher, school), cancellationToken);
            if (report.Data.Rows.Length == 0) return Invalid("Sin datos.");
            byte[] file;
            try { file = ProfessorAttendanceExcel.Create(report.Data.Rows); }
            catch (Exception error) when (error is ArgumentException or System.Xml.XmlException)
            { return Unavailable(); }

            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"AsistenciaProfesor_{from}_{to}.xlsx");
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static bool IsUnavailable(Exception error) =>
        error is SqlException or InvalidOperationException or TimeoutException;

    private static IResult Invalid(string message) => Results.Problem(statusCode: 400, title: message);
    private static IResult Unavailable() => Results.Problem(statusCode: 503, title: "El informe no está disponible.");
}
