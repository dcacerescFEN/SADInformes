using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;

namespace Application.Reports.Ceremony.PartTimeProfessors.Queries.GetPartTimeProfessors;

public sealed record GetPartTimeProfessors : IRequest<ApiResponse<IReadOnlyList<PartTimeProfessorRowDTO>>>;

public sealed class GetPartTimeProfessorsHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetPartTimeProfessors, ApiResponse<IReadOnlyList<PartTimeProfessorRowDTO>>>
{
    public async Task<ApiResponse<IReadOnlyList<PartTimeProfessorRowDTO>>> Handle(
        GetPartTimeProfessors request, CancellationToken cancellationToken)
    {
        var rows = (await procedures.SpRec_Docentes_PartTimeAsync(
                cancellationToken: cancellationToken) ?? [])
            .Select(row => new PartTimeProfessorRowDTO(
                (row.Cod_Persona ?? "").Trim(), (row.Nombre ?? "").Trim(),
                (row.Uname ?? "").Trim(), (row.MailFen ?? "").Trim(),
                (row.E_MAIL ?? "").Trim()))
            .ToList();
        return responses.Success<IReadOnlyList<PartTimeProfessorRowDTO>>(rows);
    }
}
