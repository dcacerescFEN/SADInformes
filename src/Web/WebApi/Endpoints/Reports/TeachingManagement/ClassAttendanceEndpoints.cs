using Application.Common.Mediator;
using Application.Reports.TeachingManagement.ClassAttendance.Commands.UpdateClassAttendance;
using Application.Reports.TeachingManagement.ClassAttendance.Common;
using Application.Reports.TeachingManagement.ClassAttendance.Queries.GetClassAttendance;
using Application.Reports.TeachingManagement.ClassAttendance.Queries.GetClassAttendanceFilters;
using Domain.Common;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.TeachingManagement;

public sealed class ClassAttendanceEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/teaching-management/class-attendance")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_TEACHING_MANAGEMENT)
            .WithTags("Reports/TeachingManagement");
        group.MapGet("/filters", GetFilters).WithSummary("Filtros de Asistencia de Clases");
        group.MapGet("/report", GetReport).WithSummary("Asistencia de Clases");
        group.MapGet("/export", Export).WithSummary("Asistencia de Clases en Excel");
        group.MapPost("/save", Save).RequireAuthorization(Permission.REPORT_EDIT_CLASS_ATTENDANCE)
            .WithSummary("Registra la asistencia de las clases seleccionadas");
    }

    private static async Task<IResult> GetFilters(
        IRequestDispatcher sender, IAuthorizationService authorization, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        var canEdit = (await authorization.AuthorizeAsync(context.User, Permission.REPORT_EDIT_CLASS_ATTENDANCE)).Succeeded;
        try { return Results.Ok(await sender.Send(new GetClassAttendanceFilters(canEdit), ct)); }
        catch (Exception exception) when (IsUnavailable(exception)) { return Unavailable(); }
    }

    private static async Task<IResult> GetReport(
        [AsParameters] ClassAttendanceParameters filters, int? page, int? pageSize, string? search, string? sort,
        bool? descending, IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(new GetClassAttendance(
                filters.ToFilters(), page ?? 1, pageSize ?? 10, search, sort, descending ?? false), ct));
        }
        catch (ArgumentException exception) { return Invalid(exception.Message); }
        catch (Exception exception) when (IsUnavailable(exception)) { return Unavailable(); }
    }

    private static async Task<IResult> Export(
        [AsParameters] ClassAttendanceParameters filters, IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            var report = await sender.Send(new GetClassAttendance(filters.ToFilters(), Export: true), ct);
            if (report.Data.Rows.Length == 0) return Invalid("Sin datos.");
            byte[] file;
            try { file = ClassAttendanceExcel.Create(report.Data.Rows); }
            catch (Exception exception) when (exception is ArgumentException or System.Xml.XmlException)
            { return Unavailable(); }

            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(file, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"AsistenciaClases_{filters.From}_{filters.To}.xlsx");
        }
        catch (ArgumentException exception) { return Invalid(exception.Message); }
        catch (Exception exception) when (IsUnavailable(exception)) { return Unavailable(); }
    }

    private static async Task<IResult> Save(
        UpdateClassAttendanceRequestDTO request, IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            var command = new UpdateClassAttendance(request);
            ApiResponse<UpdateClassAttendanceResultDTO> result;
            try { result = await sender.Send(command, ct); }
            catch (Exception exception) when (IsDeadlockVictim(exception))
            {
                ct.ThrowIfCancellationRequested();
                // SQL Server rolled back the batch. Reload the attendance versions in a fresh context.
                await using var scope = context.RequestServices.CreateAsyncScope();
                var retrySender = scope.ServiceProvider.GetRequiredService<IRequestDispatcher>();
                result = await retrySender.Send(command, ct);
            }
            return result.Data.Conflicts.Length == 0 ? Results.Ok(result)
                : Results.Json(result, statusCode: StatusCodes.Status409Conflict);
        }
        catch (ArgumentException exception) { return Invalid(exception.Message); }
        catch (UnauthorizedAccessException) { return Results.Forbid(); }
        catch (Exception exception) when (IsUnavailable(exception)) { return Unavailable(); }
    }

    private static bool IsUnavailable(Exception exception) =>
        exception is SqlException or DbUpdateException or InvalidOperationException or TimeoutException;

    private static bool IsDeadlockVictim(Exception exception) =>
        exception.GetBaseException() is SqlException sql && sql.Errors.Cast<SqlError>().Any(error => error.Number == 1205);

    private static IResult Invalid(string message) => Results.Problem(statusCode: 400, title: message);
    private static IResult Unavailable() => Results.Problem(statusCode: 503, title: "Asistencia de Clases no está disponible.");

    private sealed record ClassAttendanceParameters(
        [FromQuery] string? Sector, [FromQuery] string? From, [FromQuery] string? To,
        [FromQuery] string? School, [FromQuery] string? CourseStatus, [FromQuery] bool? PendingOnly)
    {
        public ClassAttendanceFilterDTO ToFilters() => new(Sector, From, To, School, CourseStatus, PendingOnly ?? false);
    }
}
