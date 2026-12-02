using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Ceremony.RegistrationStatus.Common;
using Domain.Common;

namespace Application.Reports.Ceremony.RegistrationStatus.Queries.GetCeremonyRegistrationStatus;

public sealed record GetCeremonyRegistrationStatus(string? Period, string? Careers, string? State)
    : IRequest<ApiResponse<CeremonyRegistrationReportDTO>>;

public sealed class GetCeremonyRegistrationStatusHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetCeremonyRegistrationStatus, ApiResponse<CeremonyRegistrationReportDTO>>
{
    public async Task<ApiResponse<CeremonyRegistrationReportDTO>> Handle(
        GetCeremonyRegistrationStatus request, CancellationToken cancellationToken)
    {
        var period = CeremonyRegistrationRules.Period(request.Period);
        var state = CeremonyRegistrationRules.State(request.State);
        var careers = CeremonyRegistrationRules.CareerFilters(request.Careers);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var rows = new List<CeremonyRegistrationRowDTO>();
        var counts = CeremonyRegistrationRules.States
            .Where(value => value != "TODOS")
            .ToDictionary(value => value, _ => 0, StringComparer.Ordinal);

        foreach (var career in careers)
        {
            var source = await procedures.SpRec_CeremoniaTitulacionEstadoAlumnosAsync(
                period, career.Type, career.Mention, cancellationToken: cancellationToken) ?? [];
            foreach (var row in source)
            {
                var mention = (row.Mencion ?? "").Trim();
                if (career.MentionFilter is not null && mention != career.MentionFilter) continue;
                var student = (row.Cod_Alumno ?? "").Trim();
                if (student.Length == 0 || !seen.Add($"{row.Periodo}|{student}")) continue;

                var viewState = CeremonyRegistrationRules.ViewState(row.Estado, row.Periodo);
                if (state != "TODOS" && viewState != state) continue;
                rows.Add(new CeremonyRegistrationRowDTO(
                    student,
                    (row.Nombre ?? "").Trim(),
                    (row.Rut ?? "").Trim(),
                    (row.Tipo_Alumno ?? "").Trim(),
                    mention,
                    viewState,
                    (row.Fecha ?? "").Trim(),
                    (row.CorreoFen ?? "").Trim(),
                    (row.CorreoPersonal ?? "").Trim(),
                    (row.Celular ?? "").Trim(),
                    (row.nota ?? "").Trim(),
                    row.txtNroTelefono?.ToString() ?? "",
                    (row.FechaResolucion ?? "").Trim(),
                    (row.PromocionCeremonia ?? "").Trim(),
                    (row.FechaActualizacionFuncionario ?? "").Trim()));
                if (counts.ContainsKey(viewState)) counts[viewState]++;
            }
        }

        return responses.Success(new CeremonyRegistrationReportDTO(
            period, state, careers.Select(item => item.Value).ToArray(), rows, counts));
    }
}
