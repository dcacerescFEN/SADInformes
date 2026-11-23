using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.CausalElimination.Commands.SaveCausalElimination;
using Application.Reports.Regulation.CausalElimination.Queries.GetCausalElimination;
using Application.Reports.Regulation.CausalElimination.Queries.GetCausalEliminationFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;

namespace WebApi.Endpoints.Reports.Regulation;

public sealed class CausalEliminationEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/regulation/causal-elimination")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_REGULATION)
            .WithTags("Reports/Regulation");
        group.MapGet("/filters", GetFilters)
            .WithSummary("Filtros de la causal de eliminación");
        group.MapGet("/report", GetReport)
            .WithSummary("Causal de eliminación por período");
        group.MapPost("/confirm", Confirm)
            .RequireAuthorization(Permission.REPORT_EDIT_CAUSAL_CONFIRMATION)
            .WithSummary("Confirma, rechaza o edita la causal de eliminación");
    }

    private static async Task<IResult> GetFilters(
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetCausalEliminationFilters(), cancellationToken)); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(false); }
    }

    private static async Task<IResult> GetReport(
        string? period, IRequestDispatcher sender, HttpContext context,
        CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetCausalElimination(period), cancellationToken)); }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(false); }
    }

    private static async Task<IResult> Confirm(
        SaveCausalEliminationRequestDTO request, IRequestDispatcher sender,
        IAuthService auth, HttpContext context, CancellationToken cancellationToken)
    {
        try
        {
            return Results.Ok(await sender.Send(new SaveCausalElimination(
                request, auth.AuditUserName, Address(context)), cancellationToken));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(true); }
    }

    private static bool IsUnavailable(Exception error) =>
        error is SqlException or InvalidOperationException or TimeoutException;

    private static IResult Invalid(string message) =>
        Results.Problem(statusCode: 400, title: message);

    private static IResult Unavailable(bool write) => Results.Problem(statusCode: 503, title: write
        ? "No se pudo guardar la causal de eliminación."
        : "El informe no está disponible.");

    private static string Address(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "";
}
