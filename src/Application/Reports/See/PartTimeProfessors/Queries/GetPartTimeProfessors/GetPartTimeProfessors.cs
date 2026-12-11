using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.See.PartTimeProfessors.Common;
using Domain.Common;

namespace Application.Reports.See.PartTimeProfessors.Queries.GetPartTimeProfessors;

public sealed record GetPartTimeProfessors(string? Period) : IRequest<ApiResponse<PartTimeProfessorsDTO>>;

public sealed class GetPartTimeProfessorsHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetPartTimeProfessors, ApiResponse<PartTimeProfessorsDTO>>
{
    public async Task<ApiResponse<PartTimeProfessorsDTO>> Handle(GetPartTimeProfessors request, CancellationToken ct)
    {
        var period = request.Period?.Trim();
        if (period is null || period.Length is < 1 or > 5 ||
            !(await PartTimeProfessorPeriods.LoadAsync(procedures, ct)).Any(option => option.Code == period))
            throw new ArgumentException("Seleccione un período de pregrado válido.");

        var result = await procedures.SpRec_ProfeSores_PartTimeAsync(period, cancellationToken: ct);
        var rows = result.Select(row => new PartTimeProfessorRowDTO(row.Cod_Persona, row.Nombre1, row.Nombre2,
            row.Apellido1, row.Apellido2, row.MailFEN, row.MailPersonal)).ToArray();
        return responses.Success(new PartTimeProfessorsDTO(period, rows));
    }
}
