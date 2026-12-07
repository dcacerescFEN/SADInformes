namespace Application.Reports.TeachingManagement.TeachingLoad.Queries.GetTeachingLoadFilters;

public sealed record TeachingLoadFiltersDTO(
    TeachingLoadOptionDTO[] Periods, TeachingLoadOptionDTO[] Departments, TeachingLoadRankOptionDTO[] Ranks);
