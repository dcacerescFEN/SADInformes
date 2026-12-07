using System.Globalization;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.TeachingManagement.Common;
using Domain.Common;

namespace Application.Reports.TeachingManagement.ProfessorAttendance.Queries.GetProfessorAttendancePeriods;

public sealed record GetProfessorAttendancePeriods(string? School)
    : IRequest<ApiResponse<ProfessorAttendancePeriodDTO[]>>;

public sealed class GetProfessorAttendancePeriodsHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetProfessorAttendancePeriods, ApiResponse<ProfessorAttendancePeriodDTO[]>>
{
    public async Task<ApiResponse<ProfessorAttendancePeriodDTO[]>> Handle(
        GetProfessorAttendancePeriods request, CancellationToken cancellationToken)
    {
        var school = AttendanceFilters.School(request.School);
        var (type, extraordinary) = school switch
        {
            "0" => ("%", "%"),
            "1" or "2" => ("SEMESTRAL", "%"),
            _ => ("OTRO", "NO"),
        };
        var limit = (DateTime.Today.Year - 2).ToString(CultureInfo.InvariantCulture) + "0";
        var rows = await procedures.SpRec_PeriodosAcademicosIntegralAsync(
            limit, type, extraordinary, 0, "NO", cancellationToken: cancellationToken) ?? [];
        return responses.Success(rows
            .Where(row => !string.IsNullOrWhiteSpace(row.Periodo))
            .OrderByDescending(row => row.Periodo, StringComparer.Ordinal)
            .Select(row => new ProfessorAttendancePeriodDTO(
                row.Periodo!.Trim(), string.IsNullOrWhiteSpace(row.PeriodoLargo) ? row.Periodo.Trim() : row.PeriodoLargo.Trim()))
            .ToArray());
    }
}
