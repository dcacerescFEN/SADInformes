using System.Globalization;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.PermanenceCommittee.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Regulation.PermanenceCommittee.Queries.GetPermanenceCommitteeEntry;

/// <summary>
/// Carga mínima de una fila para la pantalla de edición. No ejecuta el informe
/// ni los indicadores: solo la resolución y la última observación del alumno.
/// </summary>
public sealed record GetPermanenceCommitteeEntry(
    string? StudentCode, string? RequestCode, string? CausalPeriod, string? Name)
    : IRequest<ApiResponse<PermanenceCommitteeEntryDTO>>;

public sealed class GetPermanenceCommitteeEntryHandler(
    ISadContext context, IApiResponseService responses)
    : IRequestHandler<GetPermanenceCommitteeEntry, ApiResponse<PermanenceCommitteeEntryDTO>>
{
    public async Task<ApiResponse<PermanenceCommitteeEntryDTO>> Handle(
        GetPermanenceCommitteeEntry request, CancellationToken cancellationToken)
    {
        var studentCode = PermanenceCommitteeRules.Text(request.StudentCode);
        var requestCode = PermanenceCommitteeRules.Text(request.RequestCode);
        var causalPeriod = PermanenceCommitteeRules.Text(request.CausalPeriod);
        if (studentCode.Length == 0 || causalPeriod.Length == 0)
            throw new ArgumentException("El alumno y el período causal son obligatorios.");

        var query = context.ComitePermanenciaResoluciones.AsNoTracking()
            .Where(row => row.CodAlumno == studentCode && row.PeriodoCausal == causalPeriod);
        if (requestCode.Length > 0)
            query = query.Where(row => row.CodSolicitud == requestCode);

        var resolution = await query
            .OrderByDescending(row => row.FechaGraba)
            .ThenByDescending(row => row.IdResolucion)
            .FirstOrDefaultAsync(cancellationToken);

        var observation = await context.ComitePermanenciaObservaciones.AsNoTracking()
            .Where(row => row.CodAlumno == studentCode && row.PeriodoCausal == causalPeriod)
            .OrderByDescending(row => row.FechaGraba)
            .ThenByDescending(row => row.IdObservacion)
            .Select(row => row.Observacion)
            .FirstOrDefaultAsync(cancellationToken);

        var resolved = PermanenceCommitteeRules.Text(resolution?.Resolucion).ToUpperInvariant();
        var authority = PermanenceCommitteeRules.Text(resolution?.Autoridad);
        var committeeDate = resolution?.FechaComite?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
            ?? "";

        return responses.Success(new PermanenceCommitteeEntryDTO(
            studentCode, requestCode, causalPeriod, PermanenceCommitteeRules.Text(request.Name),
            resolved, authority, committeeDate, PermanenceCommitteeRules.Text(observation),
            resolved.Length > 0 && authority.Length > 0));
    }
}
