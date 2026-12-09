using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;
using static Application.Reports.Others.ExtracurricularOrganizations.Common.ExtracurricularOrganizationFilters;

namespace Application.Reports.Others.ExtracurricularOrganizations.Queries.GetExtracurricularParticipants;

public sealed record GetExtracurricularParticipants(string? Organization, string? Period)
    : IRequest<ApiResponse<ExtracurricularParticipantsDTO>>;

public sealed class GetExtracurricularParticipantsHandler(
    ISadContextProcedures procedures, IStudentPhotoSettings photos, IApiResponseService responses)
    : IRequestHandler<GetExtracurricularParticipants, ApiResponse<ExtracurricularParticipantsDTO>>
{
    public async Task<ApiResponse<ExtracurricularParticipantsDTO>> Handle(
        GetExtracurricularParticipants request, CancellationToken ct)
    {
        var organization = Value(request.Organization, "Seleccione un organismo válido.");
        var period = Value(request.Period, "Seleccione un período válido.");
        if (organization != All && !(await Organizations(procedures, ct)).Contains(organization, StringComparer.Ordinal))
            throw new ArgumentException("Seleccione un organismo válido.");
        if (period != All && !(await Periods(procedures, organization, ct)).Contains(period, StringComparer.Ordinal))
            throw new ArgumentException("Seleccione un período válido para este organismo.");

        var defaultPhoto = photos.BaseUrl + "perfilNN.jpg";
        var results = await procedures.SpRec_OrganismosParticipantesAsync(period, organization, ProjectType, cancellationToken: ct);
        var rows = results.Select(row => new ExtracurricularParticipantRowDTO(
            row.Nombre, string.IsNullOrWhiteSpace(row.Cod_Persona)
                ? defaultPhoto : photos.BaseUrl + Uri.EscapeDataString(row.Cod_Persona.Trim()) + ".jpg",
            row.Periodo, row.Organismo, row.Cargo, row.Observaciones, row.Cod_Alumno.Trim(), row.Carrera,
            row.Situacion, row.UdAprobadas, row.UdReprobadas, row.PeriodoAnterior,
            row.PromedioPeriodoAnterior, row.PromedioAcumulado)).ToArray();
        return responses.Success(new ExtracurricularParticipantsDTO(rows, defaultPhoto));
    }
}
