using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Regulation.PermanenceCommittee.Common;
using Domain.Common;

namespace Application.Reports.Regulation.PermanenceCommittee.Commands.SavePermanenceCommittee;

public sealed record SavePermanenceCommittee(
    SavePermanenceCommitteeRequestDTO Request, string? User)
    : IRequest<ApiResponse<SavePermanenceCommitteeResultDTO>>;

public sealed class SavePermanenceCommitteeHandler(
    ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<SavePermanenceCommittee, ApiResponse<SavePermanenceCommitteeResultDTO>>
{
    /// <summary>Resultados de <c>spIns_ObservacionComitePermanenciaResolucion</c>.</summary>
    private const int ObservationInserted = 1;
    private const int ObservationDuplicate = 0;
    private const int ObservationFirstEmpty = -1;

    public async Task<ApiResponse<SavePermanenceCommitteeResultDTO>> Handle(
        SavePermanenceCommittee request, CancellationToken cancellationToken)
    {
        var items = request.Request.Items ?? [];
        if (items.Count == 0)
            throw new ArgumentException("Debe seleccionar al menos un alumno para grabar.");

        var user = PermanenceCommitteeRules.Text(request.User);
        var saved = 0;
        var observations = 0;
        var duplicates = 0;
        var emptyObservations = 0;
        var errors = new List<string>();

        foreach (var item in items)
        {
            SavePermanenceCommitteeItem validated;
            try
            {
                validated = PermanenceCommitteeRules.ValidatedItem(item);
            }
            catch (ArgumentException error)
            {
                var code = PermanenceCommitteeRules.Text(item.CodAlumno);
                errors.Add(code.Length > 0 ? $"El alumno {code}: {error.Message}" : error.Message);
                continue;
            }

            // Un elemento inválido o fallido no deshace los anteriores: el legacy
            // grababa de a uno y reportaba los errores al final.
            try
            {
                await procedures.SpIns_ComitePermanenciaResolucionAsync(
                    validated.RequestCode, validated.StudentCode, validated.CausalPeriod,
                    validated.CommitteeDate, validated.Resolution, validated.Authority, user,
                    cancellationToken: cancellationToken);
                saved++;

                var observationResult =
                    await procedures.SpIns_ObservacionComitePermanenciaResolucionAsync(
                        validated.RequestCode, validated.StudentCode, validated.CausalPeriod,
                        validated.Observation, user, cancellationToken: cancellationToken);
                switch (observationResult)
                {
                    case ObservationInserted: observations++; break;
                    case ObservationDuplicate: duplicates++; break;
                    case ObservationFirstEmpty: emptyObservations++; break;
                }
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                // No se expone el detalle del proveedor de datos.
                errors.Add($"No fue posible grabar al alumno {validated.StudentCode}.");
            }
        }

        return responses.Success(new SavePermanenceCommitteeResultDTO(
            saved, observations, duplicates, emptyObservations, errors,
            Message(saved, observations, duplicates, emptyObservations, errors)));
    }

    private static string Message(
        int saved, int observations, int duplicates, int emptyObservations,
        IReadOnlyList<string> errors)
    {
        var message = saved > 0
            ? $"Se guardaron {saved} evaluaciones de comité."
            : "No se detectaron cambios en los registros seleccionados.";
        if (observations > 0) message += $" Se agregaron {observations} observación(es).";
        if (duplicates > 0)
            message += $" {duplicates} observación(es) ya estaban registradas.";
        if (emptyObservations > 0)
            message += $" No se guardaron {emptyObservations} observación(es) inicial(es) " +
                       "porque no pueden estar vacías.";
        if (errors.Count > 0) message += " " + string.Join(" ", errors);
        return message;
    }
}
