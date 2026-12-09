using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.NexoComunicacion.UndergraduateProfessors.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.NexoComunicacion.UndergraduateProfessors.Queries.GetUndergraduateProfessors;

public sealed record GetUndergraduateProfessors(string? Period) : IRequest<ApiResponse<UndergraduateProfessorsDTO>>;

public sealed class GetUndergraduateProfessorsHandler(
    ISadContext context, ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetUndergraduateProfessors, ApiResponse<UndergraduateProfessorsDTO>>
{
    public async Task<ApiResponse<UndergraduateProfessorsDTO>> Handle(GetUndergraduateProfessors request, CancellationToken ct)
    {
        if (request.Period?.Trim() is not { Length: > 0 and <= 5 } period
            || !await UndergraduateProfessorPeriods.Eligible(context).AnyAsync(row => row.Periodo == period, ct))
            throw new ArgumentException("Seleccione un período de pregrado válido.");

        var results = await procedures.SpRec_Informe_NexoComunicacion_ProfesoresPregradoAsync(period, cancellationToken: ct) ?? [];
        var rows = results.Select(row => new UndergraduateProfessorRowDTO(
            row.Nombre1, row.Nombre2, row.Apellido1, row.Apellido2, row.Uname, row.MailFEN,
            row.Email_Personal, row.Catedra, row.Cod_Seccion, row.Tipo_Alumno)).ToArray();
        return responses.Success(new UndergraduateProfessorsDTO(rows));
    }
}
