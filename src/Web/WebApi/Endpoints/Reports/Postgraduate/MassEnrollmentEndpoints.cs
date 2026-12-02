using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Postgraduate.MassEnrollment.Common;
using Application.Reports.Postgraduate.MassEnrollment.Commands.CreateMassEnrollment;
using Application.Reports.Postgraduate.MassEnrollment.Queries.GetMassEnrollmentFilters;
using Application.Reports.Postgraduate.MassEnrollment.Queries.GetMassEnrollmentCandidates;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;

namespace WebApi.Endpoints.Reports.Postgraduate;

public sealed class MassEnrollmentEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/postgraduate/mass-enrollment")
            .RequireAuthorization(Permission.REPORT_VIEW_POSTGRADUATE)
            .WithTags("Reports/Postgraduate");
        group.MapGet("/filters", Filters).WithSummary("Filtros de inscripción masiva");
        group.MapGet("/", Candidates).WithSummary("Alumnos disponibles para inscripción masiva");
        group.MapPost("/", Enroll)
            .RequireAuthorization(Permission.REPORT_VIEW_POSTGRADUATE)
            .WithSummary("Inscribir el lote confirmado de alumnos");
    }

    private static Task<IResult> Filters(IAuthService auth, IRequestDispatcher sender,
        string? studentType, string? modality, string? cohort,
        string? period, string? course, CancellationToken ct) =>
        Execute(async () => Results.Ok(await sender.Send(new GetMassEnrollmentFilters(
            Selection(studentType, modality, cohort, period, course), User(auth)), ct)));

    private static Task<IResult> Candidates(IAuthService auth, IRequestDispatcher sender,
        string? studentType, string? modality, string? cohort,
        string? period, string? course, CancellationToken ct) =>
        Execute(async () => Results.Ok(await sender.Send(new GetMassEnrollmentCandidates(
            Selection(studentType, modality, cohort, period, course), User(auth)), ct)));

    private static Task<IResult> Enroll(HttpContext context, IAuthService auth, IRequestDispatcher sender,
        MassEnrollmentRequestDTO request, CancellationToken ct) =>
        Execute(async () => Results.Ok(await sender.Send(new CreateMassEnrollment(request,
            User(auth), context.Connection.RemoteIpAddress?.ToString() ?? "desconocida"), ct)));

    private static MassEnrollmentSelection Selection(string? type, string? modality, string? cohort, string? period, string? course) =>
        new(type ?? "", modality ?? "", cohort ?? "", period ?? "", course ?? "");

    // Keycloak puede entregar el usuario con dominio o un actor de suplantación;
    // se usa la identidad de auditoría ya normalizada, no el claim crudo.
    private static string User(IAuthService auth) => auth.AuditUserName ?? "";

    private static async Task<IResult> Execute(Func<Task<IResult>> operation)
    {
        try { return await operation(); }
        catch (ArgumentException error) { return Results.Problem(statusCode: 400, title: error.Message); }
        catch (EnrollmentConflictException error) { return Results.Problem(statusCode: 409, title: error.Message); }
        catch (Exception error) when (error is SqlException or InvalidOperationException or TimeoutException)
        {
            return Results.Problem(statusCode: 503,
                title: "No se pudo confirmar la operación. Actualice el listado antes de reintentar.");
        }
    }
}
