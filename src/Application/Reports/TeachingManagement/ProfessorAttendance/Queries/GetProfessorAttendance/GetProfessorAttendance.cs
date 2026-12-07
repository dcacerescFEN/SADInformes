using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.TeachingManagement.Common;
using Domain.Common;

namespace Application.Reports.TeachingManagement.ProfessorAttendance.Queries.GetProfessorAttendance;

public sealed record GetProfessorAttendance(string? From, string? To, string? Teacher, string? School)
    : IRequest<ApiResponse<ProfessorAttendanceReportDTO>>;

public sealed class GetProfessorAttendanceHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetProfessorAttendance, ApiResponse<ProfessorAttendanceReportDTO>>
{
    public async Task<ApiResponse<ProfessorAttendanceReportDTO>> Handle(
        GetProfessorAttendance request, CancellationToken cancellationToken)
    {
        var (from, to) = AttendanceFilters.LegacyDateRange(request.From, request.To);
        var teacher = string.IsNullOrWhiteSpace(request.Teacher) ? "%" : request.Teacher.Trim();
        if (teacher.Length > 20 || teacher.Any(char.IsControl))
            throw new ArgumentException("El profesor seleccionado no es válido.");

        var rows = await procedures.SpRec_AsistenciaProfesorAsync(
            from, to, teacher, AttendanceFilters.School(request.School), cancellationToken: cancellationToken) ?? [];
        return responses.Success(new ProfessorAttendanceReportDTO(
            rows.Select(row => new ProfessorAttendanceRowDTO(
                row.Fecha, row.Cod_Profesor, row.NombreProfesor, row.Catedra,
                row.ClasesProgramadas, row.Asistencia, row.PorcentajeAsistencia, row.Escuela)).ToArray()));
    }
}
