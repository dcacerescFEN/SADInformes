using Application.Common.Mediator;
using Application.Reports.Cadfpreg.TeacherPayroll.Queries.GetTeacherPayroll;
using Application.Reports.Cadfpreg.TeacherPayroll.Queries.GetTeacherPayrollFilters;
using Domain.Constants;
using Microsoft.Data.SqlClient;
using WebApi.Extension;
using WebApi.Reporting;

namespace WebApi.Endpoints.Reports.Cadfpreg;

public sealed class TeacherPayrollEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/reports/cadfpreg/teacher-payroll")
            .RequireAuthorization(Permission.REPORT_ACCESS, Permission.REPORT_VIEW_CADFPREG)
            .WithTags("Reports/CADFPREG");
        group.MapGet("/filters", Filters).WithSummary("Períodos de Nómina Pago Docentes");
        group.MapGet("/report", Report).WithSummary("Nómina Pago Docentes");
        group.MapGet("/export", Export).WithSummary("Exportar Nómina Pago Docentes");
    }

    private static async Task<IResult> Filters(IRequestDispatcher sender, HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try
        {
            return Results.Ok(await sender.Send(new GetTeacherPayrollFilters(), ct));
        }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Report(string? period, IRequestDispatcher sender, HttpContext context,
        CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        try { return Results.Ok(await sender.Send(new GetTeacherPayroll(period), ct)); }
        catch (ArgumentException error) { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error)) { return Unavailable(); }
    }

    private static async Task<IResult> Export(string? period, string? format, string? search, IRequestDispatcher sender,
        HttpContext context, CancellationToken ct)
    {
        context.Response.Headers.CacheControl = "no-store";
        if (format is not ("csv" or "xlsx" or "pdf")) return Invalid("Formato de descarga inválido.");
        try
        {
            var report = await sender.Send(new GetTeacherPayroll(period), ct);
            var rows = TeacherPayrollExport.Filter(report.Data.Rows, search);
            if (rows.Length == 0) return Invalid("No hay resultados para exportar.");
            context.Response.Headers.XContentTypeOptions = "nosniff";
            var name = $"NominaPagoDocentes_{period}.{format}";
            return format switch
            {
                "csv" => Results.File(TeacherPayrollExport.Csv(rows), "text/csv; charset=utf-8", name),
                "xlsx" => Results.File(TeacherPayrollExport.Excel(rows), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name),
                _ => Results.File(TeacherPayrollExport.Pdf(period!, rows), "application/pdf", name)
            };
        }
        catch (ArgumentException error) when (error.ParamName == "Period") { return Invalid(error.Message); }
        catch (Exception error) when (IsUnavailable(error) || error is ArgumentException or System.Xml.XmlException)
        { return Unavailable(); }
    }

    private static bool IsUnavailable(Exception error) => error is SqlException or InvalidOperationException or TimeoutException;
    private static IResult Invalid(string message) => Results.Problem(statusCode: 400, title: message);
    private static IResult Unavailable() => Results.Problem(statusCode: 503, title: "La nómina no está disponible.");
}
