using System.Data;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.TeachingManagement.ClassAttendance.Common;
using Domain.Common;
using Domain.Entities.Sad.Tables.dbo;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.TeachingManagement.ClassAttendance.Commands.UpdateClassAttendance;

public sealed record UpdateClassAttendance(UpdateClassAttendanceRequestDTO Request)
    : IRequest<ApiResponse<UpdateClassAttendanceResultDTO>>;

public sealed class UpdateClassAttendanceHandler(
    ISadContext db, IAuthService auth, IApiResponseService responses)
    : IRequestHandler<UpdateClassAttendance, ApiResponse<UpdateClassAttendanceResultDTO>>
{
    public async Task<ApiResponse<UpdateClassAttendanceResultDTO>> Handle(UpdateClassAttendance command, CancellationToken cancellationToken)
    {
        var user = auth.AuditUserName?.Trim();
        if (string.IsNullOrWhiteSpace(user) || user.Length > 20 || user.Any(char.IsControl))
            throw new UnauthorizedAccessException();

        var request = command.Request;
        if (request.Filters is null || request.Changes is not { Length: > 0 and <= 500 } candidates
            || candidates.Any(row => row is null || row.Id <= 0 || row.Version?.Length != 64
                || (row.Attended ? row.Observation is not null : !ClassAttendanceRules.IsObservation(row.Observation))))
            throw new ArgumentException("Selecciona entre 1 y 500 cambios de asistencia válidos.");

        var changes = candidates.Select(row => row!).OrderBy(row => row.Id).ToArray();
        var ids = changes.Select(row => row.Id).Distinct().ToArray();
        if (ids.Length != changes.Length) throw new ArgumentException("Una actividad aparece más de una vez.");

        var range = ClassAttendanceRange.Parse(request.Filters);
        await using var transaction = await db.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var eligible = (await ClassAttendanceQuery.Activities(db, range)
            .Where(row => ids.Contains(row.Id)).Select(row => row.Id).ToArrayAsync(cancellationToken)).ToHashSet();
        var stored = await db.AsistenciaClases.Where(row => ids.Contains(row.IdActividad))
            .ToDictionaryAsync(row => row.IdActividad, cancellationToken);
        var conflicts = new List<int>();
        var changed = false;
        var date = DateTime.Now;

        foreach (var change in changes)
        {
            stored.TryGetValue(change.Id, out var row);
            if (!eligible.Contains(change.Id) || !string.Equals(
                change.Version, ClassAttendanceRules.Version(change.Id, row), StringComparison.Ordinal))
            {
                conflicts.Add(change.Id);
                continue;
            }

            if (row?.Asistencia == change.Attended && row.Observaciones == change.Observation) continue;

            if (row is null)
            {
                row = new AsistenciaClase { IdActividad = change.Id };
                db.AsistenciaClases.Add(row);
            }
            row.Asistencia = change.Attended;
            row.Observaciones = change.Observation;
            row.Usuario = user;
            row.Fecha = date;
            db.AsistenciaClasesAuditoria.Add(new AsistenciaClasesAuditorium
            {
                IdActividad = change.Id, Asistencia = change.Attended,
                Observaciones = change.Observation, Usuario = user, Fecha = date,
            });
            changed = true;
        }

        if (changed) await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return responses.Success(new UpdateClassAttendanceResultDTO(changes.Length - conflicts.Count, conflicts.ToArray()));
    }
}
