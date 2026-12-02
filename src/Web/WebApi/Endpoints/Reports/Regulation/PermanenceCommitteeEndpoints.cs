using System.Globalization;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommittee;
using Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommitteeObservation;
using Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommittee;
using Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommitteeEntry;
using Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommitteeFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Regulation;

public sealed class PermanenceCommitteeEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/regulation/permanence-committee")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_REGULATION)
            .WithTags("Reports/Regulation");
        group.MapGet("/filters", GetFilters)
            .WithSummary("Filtros de la evaluación del Comité de Permanencia");
        group.MapGet("/report", GetReport)
            .WithSummary("Evaluación del Comité de Permanencia");
        group.MapGet("/entry", GetEntry)
            .WithSummary("Evaluación del Comité de Permanencia para edición");
        group.MapGet("/export", Export)
            .WithSummary("Evaluación del Comité de Permanencia en Excel");
        group.MapPost("/save", Save)
            .RequireAuthorization(Permission.REPORT_EDIT_PERMANENCE_COMMITTEE)
            .WithSummary("Graba la evaluación del Comité de Permanencia");
        group.MapPost("/observation", SaveObservation)
            .RequireAuthorization(Permission.REPORT_EDIT_PERMANENCE_COMMITTEE)
            .WithSummary("Graba la observación del Comité de Permanencia");
    }

    private static async Task<IResult> GetFilters(
        string? period, string? career, IRequestDispatcher sender, HttpContext context,
        CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(
                new GetPermanenceCommitteeFilters(period, career), cancellationToken));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> GetReport(
        string? period, string? entryYear, string? career, IRequestDispatcher sender,
        HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(
                new GetPermanenceCommittee(period, entryYear, career), cancellationToken));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> GetEntry(
        string? studentCode, string? requestCode, string? causalPeriod, string? name,
        IRequestDispatcher sender, HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(
                new GetPermanenceCommitteeEntry(studentCode, requestCode, causalPeriod, name),
                cancellationToken));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Export(
        string? period, string? entryYear, string? career, IRequestDispatcher sender,
        HttpContext context, CancellationToken cancellationToken)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            var report = await sender.Send(
                new GetPermanenceCommittee(period, entryYear, career), cancellationToken);
            if (report.Data.Rows.Count == 0) return Invalid("Sin datos.");
            byte[] file;
            try { file = PermanenceCommitteeExcel.Create(report.Data.Rows); }
            catch (Exception error) when (error is ArgumentException or System.Xml.XmlException)
            { return Unavailable(); }
            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                FileName(report.Data.Period));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Save(
        SavePermanenceCommitteeRequestDTO request, IRequestDispatcher sender,
        IAuthService auth, CancellationToken cancellationToken)
    {
        try
        {
            return Results.Ok(await sender.Send(
                new SavePermanenceCommittee(request, auth.AuditUserName), cancellationToken));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> SaveObservation(
        SavePermanenceCommitteeObservationRequestDTO request, IRequestDispatcher sender,
        IAuthService auth, CancellationToken cancellationToken)
    {
        try
        {
            return Results.Ok(await sender.Send(
                new SavePermanenceCommitteeObservation(request, auth.AuditUserName),
                cancellationToken));
        }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static string FileName(string period) =>
        "evaluacion_comite_permanencia_" +
        (period.Length > 0 ? period : DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)) +
        ".xlsx";

    private static bool IsUnavailable(Exception error) =>
        error is SqlException or InvalidOperationException or TimeoutException;

    private static IResult Invalid(string message) => Results.Problem(statusCode: 400, title: message);

    private static IResult Unavailable() =>
        Results.Problem(statusCode: 503, title: "El informe no está disponible.");
}
