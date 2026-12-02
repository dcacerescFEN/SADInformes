using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Ceremony.RegistrationStatus.Common;
using Domain.Common;

namespace Application.Reports.Ceremony.RegistrationStatus.Commands.UpdateCeremonyRegistration;

public sealed record UpdateCeremonyRegistration(
    UpdateCeremonyRegistrationRequestDTO Request, string User)
    : IRequest<ApiResponse<UpdateCeremonyRegistrationResultDTO>>;

public sealed record UpdateCeremonyRegistrationResultDTO(bool Updated);

public sealed class UpdateCeremonyRegistrationHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<UpdateCeremonyRegistration, ApiResponse<UpdateCeremonyRegistrationResultDTO>>
{
    private static readonly string[] EditableStates =
        ["PENDIENTE", "PRE CONFIRMADO", "CONFIRMADO", "POSPUESTO", "RENUNCIADO", "NO CONFIRMADO"];

    public async Task<ApiResponse<UpdateCeremonyRegistrationResultDTO>> Handle(
        UpdateCeremonyRegistration request, CancellationToken cancellationToken)
    {
        var input = request.Request;
        var period = CeremonyRegistrationRules.Period(input.Period);
        var student = (input.StudentCode ?? "").Trim();
        var state = (input.State ?? "").Trim().ToUpperInvariant();
        if (student.Length == 0) throw new ArgumentException("El alumno no es válido.");
        if (!EditableStates.Contains(state)) throw new ArgumentException("El estado no es válido.");
        if (string.IsNullOrWhiteSpace(request.User) || request.User.Length > 20)
            throw new ArgumentException("No se pudo identificar al usuario.");

        var rows = await procedures.SpRec_CeremoniaTitulacionEstadoAlumnosAsync(
            period, input.StudentType, input.Mention, cancellationToken: cancellationToken) ?? [];
        var row = rows.FirstOrDefault(item => (item.Cod_Alumno ?? "").Trim() == student)
            ?? throw new ArgumentException("El alumno no pertenece al período seleccionado.");

        var phone = int.TryParse(input.UpdateNumber?.Trim(), out var number) ? number : (int?)null;
        await procedures.SpMod_CeremoniaTitulacionAlumnoAsync(
            student, period, state, row.Profesor1, row.txtOtroProfesor,
            row.txtNombreInvitado1, row.txtApellidoInvitado1, row.txtCorreoInvitado1,
            row.txtVinculoInvitado1, row.txtNombreInvitado2, row.txtApellidoInvitado2,
            row.txtCorreoInvitado2, row.txtVinculoInvitado2, row.txtNombreInvitado3,
            row.txtApellidoInvitado3, row.txtCorreoInvitado3, row.txtVinculoInvitado3,
            row.txtDireccion, row.txtComuna, row.txtCodPostal, row.PeriodoFuturo,
            row.PC, row.Navegador, request.User, row.Cod_Profesor1, row.Cod_Profesor2,
            row.Profesor2, phone ?? row.txtNroTelefono, cancellationToken: cancellationToken);
        return responses.Success(new UpdateCeremonyRegistrationResultDTO(true));
    }
}
