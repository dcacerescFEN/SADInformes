using System.Globalization;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;

namespace Application.Reports.TeachingManagement.RoomUsage.Queries.GetRoomUsage;

public sealed record GetRoomUsage(string? From, string? To, string? Room, string? School)
    : IRequest<ApiResponse<RoomUsageReportDTO>>;

public sealed class GetRoomUsageHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetRoomUsage, ApiResponse<RoomUsageReportDTO>>
{
    private static readonly DateOnly MinimumSqlDate = new(1753, 1, 1);

    public async Task<ApiResponse<RoomUsageReportDTO>> Handle(GetRoomUsage request, CancellationToken cancellationToken)
    {
        if (!DateOnly.TryParseExact(request.From, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var from)
            || !DateOnly.TryParseExact(request.To, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var to)
            || from < MinimumSqlDate || to < from)
        {
            throw new ArgumentException("Selecciona un rango de fechas válido.");
        }

        var room = string.IsNullOrWhiteSpace(request.Room) ? "%" : request.Room.Trim();
        if (room.Length > 15 || room.Any(char.IsControl))
            throw new ArgumentException("La sala seleccionada no es válida.");

        var school = string.IsNullOrWhiteSpace(request.School) ? "0" : request.School.Trim();
        if (school is not ("0" or "1" or "2" or "3"))
            throw new ArgumentException("La escuela seleccionada no es válida.");

        var data = await procedures.SpRec_UsodeSalasAsync(
            from.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
            to.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture),
            room, school, cancellationToken: cancellationToken) ?? [];

        return responses.Success(new RoomUsageReportDTO(
            data.Select(row => new RoomUsageRowDTO(
                row.Fecha, row.Catedra, row.Tipo, row.Sala, row.ClasesProgramadas,
                row.Asistencia, row.PorcentajeAsistencia, row.Escuela)).ToArray()));
    }
}
