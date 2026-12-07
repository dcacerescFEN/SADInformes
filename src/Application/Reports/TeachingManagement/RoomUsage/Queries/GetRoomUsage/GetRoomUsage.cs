using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.TeachingManagement.Common;
using Domain.Common;

namespace Application.Reports.TeachingManagement.RoomUsage.Queries.GetRoomUsage;

public sealed record GetRoomUsage(string? From, string? To, string? Room, string? School)
    : IRequest<ApiResponse<RoomUsageReportDTO>>;

public sealed class GetRoomUsageHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetRoomUsage, ApiResponse<RoomUsageReportDTO>>
{
    public async Task<ApiResponse<RoomUsageReportDTO>> Handle(GetRoomUsage request, CancellationToken cancellationToken)
    {
        var (from, to) = AttendanceFilters.LegacyDateRange(request.From, request.To);

        var room = string.IsNullOrWhiteSpace(request.Room) ? "%" : request.Room.Trim();
        if (room.Length > 15 || room.Any(char.IsControl))
            throw new ArgumentException("La sala seleccionada no es válida.");

        var data = await procedures.SpRec_UsodeSalasAsync(
            from, to, room, AttendanceFilters.School(request.School), cancellationToken: cancellationToken) ?? [];

        return responses.Success(new RoomUsageReportDTO(
            data.Select(row => new RoomUsageRowDTO(
                row.Fecha, row.Catedra, row.Tipo, row.Sala, row.ClasesProgramadas,
                row.Asistencia, row.PorcentajeAsistencia, row.Escuela)).ToArray()));
    }
}
