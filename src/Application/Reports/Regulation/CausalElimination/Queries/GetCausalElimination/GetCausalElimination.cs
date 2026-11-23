using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.CausalElimination.Common;
using Domain.Common;

namespace Application.Reports.Regulation.CausalElimination.Queries.GetCausalElimination;

public sealed record GetCausalElimination(string? Period)
    : IRequest<ApiResponse<CausalEliminationReportDTO>>;

public sealed class GetCausalEliminationHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetCausalElimination, ApiResponse<CausalEliminationReportDTO>>
{
    public async Task<ApiResponse<CausalEliminationReportDTO>> Handle(
        GetCausalElimination request, CancellationToken cancellationToken)
    {
        var period = CausalEliminationRules.Period(request.Period);

        var data = await procedures.SpRec_AlumnosCausalEliminacionAsync(
            period, cancellationToken: cancellationToken) ?? [];

        var rows = new CausalEliminationRowDTO[data.Count];
        for (var index = 0; index < data.Count; index++)
        {
            var row = data[index];
            rows[index] = new CausalEliminationRowDTO(
                CausalEliminationRules.Text(row.Cod_Alumno),
                CausalEliminationRules.Text(row.Nombre),
                CausalEliminationRules.Text(row.Tipo_Alumno),
                CausalEliminationRules.Text(row.Situacion),
                CausalEliminationRules.Flag(row.AproboMenosUdPrimerSem),
                CausalEliminationRules.Flag(row.AproboMenosUdPrimerAño),
                CausalEliminationRules.Flag(row.AproboMenosUdSemVerano),
                CausalEliminationRules.Flag(row.AproboMenosUdSemNormal),
                CausalEliminationRules.Flag(row.Reprobo2Vez),
                CausalEliminationRules.Flag(row.Reprobo3Vez),
                CausalEliminationRules.Flag(row.Reprobo4vez),
                CausalEliminationRules.Flag(row.ReproboMas100Ud),
                CausalEliminationRules.Flag(row.Ausencia),
                CausalEliminationRules.Flag(row.MasDe8Años),
                CausalEliminationRules.Flag(row.AproboMenosUdNuevasSemestre),
                row.Confirmado,
                CausalEliminationRules.Text(row.Responsable),
                CausalEliminationRules.Text(row.FechaConfirma));
        }

        return responses.Success(new CausalEliminationReportDTO(period, rows));
    }
}
