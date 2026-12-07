using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;

namespace Application.Reports.TeachingManagement.ProfessorAttendance.Queries.GetProfessorAttendanceTeachers;

public sealed record GetProfessorAttendanceTeachers(string? Period)
    : IRequest<ApiResponse<ProfessorAttendanceTeacherDTO[]>>;

public sealed class GetProfessorAttendanceTeachersHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetProfessorAttendanceTeachers, ApiResponse<ProfessorAttendanceTeacherDTO[]>>
{
    public async Task<ApiResponse<ProfessorAttendanceTeacherDTO[]>> Handle(
        GetProfessorAttendanceTeachers request, CancellationToken cancellationToken)
    {
        var period = request.Period?.Trim();
        if (period is null || period.Length != 5 || !period.All(char.IsAsciiLetterOrDigit))
            throw new ArgumentException("El período seleccionado no es válido.");

        var rows = await procedures.SpRec_DocentesAsync(false, period, cancellationToken: cancellationToken) ?? [];
        return responses.Success<ProfessorAttendanceTeacherDTO[]>(
        [
            new("%", "TODOS"),
            .. rows.Select(row => new ProfessorAttendanceTeacherDTO(row.Cod_Persona.Trim(), row.Nombre.Trim())),
        ]);
    }
}
