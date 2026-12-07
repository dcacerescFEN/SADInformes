using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.PendingGrades.Common;
using Domain.Common;

namespace Application.Reports.Others.PendingGrades.Queries.GetPendingGrades;

public sealed record GetPendingGrades(string? Period, string? Executive) : IRequest<ApiResponse<PendingGradesDTO>>;

public sealed class GetPendingGradesHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetPendingGrades, ApiResponse<PendingGradesDTO>>
{
    public async Task<ApiResponse<PendingGradesDTO>> Handle(
        GetPendingGrades request, CancellationToken cancellationToken)
    {
        const string invalidPeriod = "El período no es válido.";
        const string invalidExecutive = "El ejecutivo no es válido.";
        if (!PendingGradesCatalogues.IsValidCode(request.Period, 5))
            throw new ArgumentException(invalidPeriod);
        if (!PendingGradesCatalogues.IsValidCode(request.Executive, 30))
            throw new ArgumentException(invalidExecutive);

        var periods = await PendingGradesCatalogues.GetPeriods(procedures, cancellationToken);
        var period = periods.FirstOrDefault(row => row.Periodo == request.Period)?.Periodo
            ?? throw new ArgumentException(invalidPeriod);
        var executives = await PendingGradesCatalogues.GetExecutives(procedures, cancellationToken);
        var executive = executives.FirstOrDefault(row => row.Usuario == request.Executive)?.Usuario
            ?? throw new ArgumentException(invalidExecutive);

        var rows = await procedures.SpRec_AlumnosConNotasPendientesAsync(
            period, executive, cancellationToken: cancellationToken) ?? [];
        return responses.Success(new PendingGradesDTO(rows.Select(row => new PendingGradesRowDTO(
            row.Nombre, row.Cod_Alumno, row.Cod_Catedra, row.Nom_Catedra, row.Cod_Seccion, row.Profesor)).ToArray()));
    }
}
