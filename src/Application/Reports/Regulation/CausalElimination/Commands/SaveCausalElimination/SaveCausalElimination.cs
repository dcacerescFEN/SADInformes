using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.CausalElimination.Common;
using Domain.Common;
using Domain.Entities.Sad.Sp;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Regulation.CausalElimination.Commands.SaveCausalElimination;

public sealed record SaveCausalElimination(
    SaveCausalEliminationRequestDTO Request, string? User, string? ClientAddress)
    : IRequest<ApiResponse<SaveCausalEliminationResultDTO>>;

public sealed class SaveCausalEliminationHandler(
    ISadContextProcedures procedures, ISadContext context, IEmailSender email,
    IApiResponseService responses)
    : IRequestHandler<SaveCausalElimination, ApiResponse<SaveCausalEliminationResultDTO>>
{
    public async Task<ApiResponse<SaveCausalEliminationResultDTO>> Handle(
        SaveCausalElimination request, CancellationToken cancellationToken)
    {
        var code = CausalEliminationRules.StudentCode(request.Request.StudentCode);
        var period = CausalEliminationRules.Period(request.Request.Period);
        var mode = CausalEliminationRules.Mode(request.Request.Mode);

        // No Confirmar guarda todas las causales en falso, como el legacy.
        var noConfirm = mode == CausalEliminationRules.NoConfirmMode;
        var primerSemestre = !noConfirm && request.Request.AproboMenosUdPrimerSem;
        var semestreNormal = !noConfirm && request.Request.AproboMenosUdSemNormal;
        var nuevasSemestre = !noConfirm && request.Request.AproboMenosUdNuevasSemestre;
        var semestreVerano = !noConfirm && request.Request.AproboMenosUdSemVerano;
        var reprobo2 = !noConfirm && request.Request.Reprobo2Vez;
        var reprobo3 = !noConfirm && request.Request.Reprobo3Vez;
        var reprobo4 = !noConfirm && request.Request.Reprobo4Vez;
        var mas100 = !noConfirm && request.Request.ReproboMas100Ud;
        var ausencia = !noConfirm && request.Request.Ausencia;
        var mas8 = !noConfirm && request.Request.MasDe8Anios;

        var anyCausal = CausalEliminationRules.AnyCausal(
            primerSemestre, semestreNormal, nuevasSemestre, semestreVerano,
            reprobo2, reprobo3, reprobo4, mas100, ausencia, mas8);

        var current = await CurrentRow(context, code, period, cancellationToken);
        if (mode == CausalEliminationRules.EditMode && !Editable(current))
            throw new ArgumentException("El registro seleccionado no está confirmado con causal.");

        var action = mode == CausalEliminationRules.EditMode
            ? CausalEliminationRules.EditAction
            : CausalEliminationRules.ConfirmAction;
        var situation = mode == CausalEliminationRules.ConfirmMode && anyCausal
            ? CausalEliminationRules.CausalSituation
            : "";

        await procedures.SpPro_ConfirmarCausalEliminacionAsync(
            code, period, primerSemestre, semestreNormal, nuevasSemestre, semestreVerano,
            reprobo2, reprobo3, reprobo4, mas100, ausencia, mas8,
            CausalEliminationRules.Text(request.User), request.ClientAddress?.Trim() ?? "",
            action, situation, cancellationToken: cancellationToken);

        var message = mode == CausalEliminationRules.EditMode
            ? $"Se actualizó la confirmación de causales para el alumno {code}."
            : $"Se guardó la revisión de causales para el alumno {code}.";
        var sent = false;

        // Solo se notifica al confirmar con causales un alumno que aún no lo estaba.
        if (mode == CausalEliminationRules.ConfirmMode && anyCausal && current is not { Confirmed: true })
        {
            (sent, message) = await Notify(
                context, email, code,
                CausalEliminationRules.SelectedCausals(
                    primerSemestre, semestreNormal, nuevasSemestre, semestreVerano,
                    reprobo2, reprobo3, reprobo4, mas100, ausencia, mas8),
                cancellationToken);
        }

        return responses.Success(new SaveCausalEliminationResultDTO(sent, message));
    }

    private sealed record CausalState(bool Confirmed, bool AnyCausal);

    /// <summary>
    /// Consulta liviana por la clave indexada (Periodo, Cod_Alumno); no ejecuta
    /// spRec_AlumnosCausalEliminacion, que calcula el informe completo.
    /// </summary>
    private static async Task<CausalState> CurrentRow(
        ISadContext context, string code, string period, CancellationToken cancellationToken)
    {
        var row = await context.CausalEliminacionRevisiones.AsNoTracking()
            .Where(item => item.Periodo == period && item.CodAlumno == code)
            .Select(item => new
            {
                item.AproboMenosUdPrimerSem,
                item.AproboMenosUdSemNormal,
                item.AproboMenosUdNuevasSemestre,
                item.AproboMenosUdSemVerano,
                item.Reprobo2vez,
                item.Reprobo3vez,
                item.Reprobo4vez,
                item.ReproboMas100Ud,
                item.Ausencia,
                item.MasDe8Anios,
            })
            .FirstOrDefaultAsync(cancellationToken);

        return row is null
            ? new CausalState(false, false)
            : new CausalState(true, CausalEliminationRules.AnyCausal(
                row.AproboMenosUdPrimerSem, row.AproboMenosUdSemNormal,
                row.AproboMenosUdNuevasSemestre, row.AproboMenosUdSemVerano,
                row.Reprobo2vez, row.Reprobo3vez, row.Reprobo4vez,
                row.ReproboMas100Ud, row.Ausencia, row.MasDe8Anios));
    }

    private static bool Editable(CausalState row) => row.Confirmed && row.AnyCausal;

    private static async Task<(bool Sent, string Message)> Notify(
        ISadContext context, IEmailSender email, string code,
        IReadOnlyList<string> causals, CancellationToken cancellationToken)
    {
        var person = await (from student in context.Alumnos.AsNoTracking()
                            join persona in context.Personas.AsNoTracking()
                                on student.CodPersona equals persona.CodPersona
                            where student.CodAlumno == code
                            select new
                            {
                                persona.Uname,
                                persona.EMail,
                                persona.Nombre1,
                                persona.Apellido1,
                                persona.Sexo,
                                persona.Genero,
                            }).FirstOrDefaultAsync(cancellationToken);
        if (person is null)
            return (false, "La revisión fue guardada, pero no se encontraron los datos del alumno para notificarlo.");

        var fen = FenAddress(person.Uname);
        var personal = (person.EMail ?? "").Trim();
        var address = fen.Length > 0 ? fen : personal;
        if (address.Length == 0)
            return (false, "La revisión fue guardada, pero el alumno no tiene un correo electrónico registrado.");

        IReadOnlyList<string> copy = fen.Length > 0 && personal.Length > 0
            && !string.Equals(fen, personal, StringComparison.OrdinalIgnoreCase)
            ? new[] { personal }
            : Array.Empty<string>();
        var greeting = string.Equals((person.Genero ?? person.Sexo ?? "").Trim(),
            "FEMENINO", StringComparison.OrdinalIgnoreCase) ? "Estimada" : "Estimado";
        var name = $"{person.Nombre1} {person.Apellido1}".Trim();

        try
        {
            await email.SendAsync(new EmailMessage(
                address, copy, [], CausalEliminationNotification.Subject,
                CausalEliminationNotification.Body(greeting, name, causals),
                CausalEliminationNotification.Attachments()), cancellationToken);
            return (true, $"Se guardó la revisión de causales y se envió la notificación al alumno {code}.");
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            // El envío es best-effort: la confirmación ya quedó guardada.
            return (false, $"La revisión fue guardada, pero no fue posible enviar la notificación al alumno {code}.");
        }
    }

    private static string FenAddress(string? uname)
    {
        var account = uname?.Trim() ?? "";
        return account.Length == 0 ? "" : account + "@fen.uchile.cl";
    }
}
