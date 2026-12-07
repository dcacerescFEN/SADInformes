using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Cadfpreg.TeacherPayroll.Queries.GetTeacherPayrollFilters;

public sealed record GetTeacherPayrollFilters : IRequest<ApiResponse<TeacherPayrollFiltersDTO>>;

public sealed class GetTeacherPayrollFiltersHandler(
    ISadContext sad, ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetTeacherPayrollFilters, ApiResponse<TeacherPayrollFiltersDTO>>
{
    public async Task<ApiResponse<TeacherPayrollFiltersDTO>> Handle(GetTeacherPayrollFilters request, CancellationToken ct)
    {
        var results = await procedures.SpRec_PeriodosAcademicosXTipoAsync(
            "PERÍODO", "PREGRADO", "19000", cancellationToken: ct) ?? [];
        var periods = results.Where(row => !string.IsNullOrWhiteSpace(row.Periodo))
            .Select(row => new TeacherPayrollPeriodDTO(row.Periodo!, row.PeriodoLargo ?? row.Periodo!))
            .DistinctBy(row => row.Value).OrderByDescending(row => row.Value, StringComparer.Ordinal).ToArray();
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var activeSemesters = await sad.PeriodosAcademicos.AsNoTracking()
            .Where(row => row.Tipo == "SEMESTRAL" && row.InicioPeriodo < tomorrow && row.FinPeriodo >= today)
            .OrderByDescending(row => row.InicioPeriodo).ThenByDescending(row => row.Periodo)
            .Select(row => row.Periodo)
            .ToListAsync(ct);
        var defaultPeriod = activeSemesters.FirstOrDefault(value => periods.Any(period => period.Value == value));
        return responses.Success(new TeacherPayrollFiltersDTO(periods, defaultPeriod));
    }
}
