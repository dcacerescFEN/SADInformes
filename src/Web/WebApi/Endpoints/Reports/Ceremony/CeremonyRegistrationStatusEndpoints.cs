using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationFilters;
using Application.Reports.Ceremony.RegistrationStatus.Commands.AddCeremonyStudent;
using Application.Reports.Ceremony.RegistrationStatus.Commands.UpdateCeremonyRegistration;
using Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyStudents;
using Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationStatus;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Ceremony;

public sealed class CeremonyRegistrationStatusEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/ceremony/registration-status")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_CEREMONY)
            .WithTags("Reports/Ceremony");
        group.MapGet("/filters", Filters).WithSummary("Filtros de inscripción a la ceremonia");
        group.MapGet("/report", Report).WithSummary("Estado de inscripción a la ceremonia");
        group.MapGet("/export", Export).WithSummary("Estado de inscripción a la ceremonia en Excel");
        group.MapGet("/students", Students).WithSummary("Alumnos disponibles para agregar a la ceremonia");
        group.MapPost("/students", AddStudent)
            .RequireAuthorization(Permission.REPORT_EDIT_CEREMONY)
            .WithSummary("Agrega un alumno a la ceremonia");
        group.MapPost("/update", Update)
            .RequireAuthorization(Permission.REPORT_EDIT_CEREMONY)
            .WithSummary("Actualiza el estado de inscripción a la ceremonia");
    }

    private static async Task<IResult> Filters(
        IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetCeremonyRegistrationFilters(), ct)); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Report(
        string? period, string? careers, string? state, IRequestDispatcher sender,
        HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(
                new GetCeremonyRegistrationStatus(period, careers, state), ct));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Students(
        string? period, string? promotion, string? career, string? text,
        IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(
                new GetCeremonyStudents(period, promotion, career, text), ct));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> AddStudent(
        AddCeremonyStudentRequestDTO request, IRequestDispatcher sender,
        IAuthService auth, CancellationToken ct)
    {
        try
        {
            return Results.Ok(await sender.Send(new AddCeremonyStudent(
                request.Period, request.Promotion, request.Career, request.StudentCode,
                request.Text, auth.AuditUserName ?? ""), ct));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Update(
        UpdateCeremonyRegistrationRequestDTO request, IRequestDispatcher sender,
        IAuthService auth, CancellationToken ct)
    {
        try
        {
            return Results.Ok(await sender.Send(
                new UpdateCeremonyRegistration(request, auth.AuditUserName ?? ""), ct));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Export(
        string? period, string? careers, string? state, IRequestDispatcher sender,
        HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            var report = await sender.Send(
                new GetCeremonyRegistrationStatus(period, careers, state), ct);
            byte[] file = CeremonyRegistrationExcel.Create(report.Data.Rows);
            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Informe de Ceremonia {report.Data.Period}.xlsx");
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static bool IsUnavailable(Exception error) =>
        error is SqlException or InvalidOperationException or TimeoutException;

    private static IResult Invalid(string message) => Results.Problem(statusCode: 400, title: message);

    private static IResult Unavailable() =>
        Results.Problem(statusCode: 503, title: "El informe no está disponible.");
}
