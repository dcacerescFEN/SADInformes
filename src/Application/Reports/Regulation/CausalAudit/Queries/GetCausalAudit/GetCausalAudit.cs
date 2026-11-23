using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.CausalAudit.Common;
using Domain.Common;

namespace Application.Reports.Regulation.CausalAudit.Queries.GetCausalAudit;

public sealed record GetCausalAudit(string? Period, string? Career, string? State)
    : IRequest<ApiResponse<CausalAuditReportDTO>>;

public sealed class GetCausalAuditHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetCausalAudit, ApiResponse<CausalAuditReportDTO>>
{
    public async Task<ApiResponse<CausalAuditReportDTO>> Handle(
        GetCausalAudit request, CancellationToken cancellationToken)
    {
        var period = CausalAuditRules.Period(request.Period);
        var career = CausalAuditRules.Career(request.Career);
        var state = CausalAuditRules.State(request.State);

        var data = await procedures.SpRec_AuditoriaCausalEliminacionAsync(
            period, career, state, cancellationToken: cancellationToken) ?? [];

        var rows = new CausalAuditRowDTO[data.Count];
        for (var index = 0; index < data.Count; index++)
        {
            var row = data[index];
            rows[index] = new CausalAuditRowDTO(
                Text(row.Cod_Alumno), Text(row.Nombre), Text(row.Carrera),
                Text(row.SituacionAcademica), Text(row.PeriodoCausal), Text(row.EstadoAuditoria),
                Text(row.UsuarioConfirma), Text(row.FechaConfirma));
        }

        return responses.Success(new CausalAuditReportDTO(period, career, state, rows));
    }

    private static string Text(string? value) => value?.Trim() ?? "";
}
