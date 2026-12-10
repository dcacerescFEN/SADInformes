namespace Application.Reports.See.PendingRecords.Queries.GetPendingRecordFilters;

public sealed record PendingRecordFiltersDTO(IReadOnlyList<string> Periods, string? DefaultPeriod);
