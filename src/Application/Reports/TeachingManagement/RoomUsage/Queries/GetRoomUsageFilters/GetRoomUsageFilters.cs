using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;

namespace Application.Reports.TeachingManagement.RoomUsage.Queries.GetRoomUsageFilters;

public sealed record GetRoomUsageFilters : IRequest<ApiResponse<RoomUsageFiltersDTO>>;

public sealed class GetRoomUsageFiltersHandler(ISadContextProcedures procedures, IApiResponseService responses)
    : IRequestHandler<GetRoomUsageFilters, ApiResponse<RoomUsageFiltersDTO>>
{
    public async Task<ApiResponse<RoomUsageFiltersDTO>> Handle(
        GetRoomUsageFilters request, CancellationToken cancellationToken)
    {
        var rooms = await procedures.SpRec_SalasAsync(cancellationToken: cancellationToken) ?? [];
        return responses.Success(new RoomUsageFiltersDTO(
            [
                new("%", "TODAS"),
                .. rooms.Select(room => new RoomUsageOptionDTO(
                    room.Cod_Sala.Trim(),
                    string.IsNullOrWhiteSpace(room.Sala) ? room.Cod_Sala.Trim() : room.Sala.Trim().ToUpperInvariant())),
            ],
            [new("0", "TODAS"), new("1", "PREGRADO"), new("2", "POSTGRADO FT"), new("3", "POSTGRADO EXECUTIVE")]));
    }
}
