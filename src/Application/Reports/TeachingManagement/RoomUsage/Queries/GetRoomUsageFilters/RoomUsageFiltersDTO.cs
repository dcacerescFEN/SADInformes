namespace Application.Reports.TeachingManagement.RoomUsage.Queries.GetRoomUsageFilters;

public sealed record RoomUsageFiltersDTO(RoomUsageOptionDTO[] Rooms, RoomUsageOptionDTO[] Schools);
