namespace Application.Reports.See.RecordRequestBase.Queries.GetRecordRequestBaseFilters;

public sealed record RecordRequestBaseFiltersDTO(IReadOnlyList<string> Periods, string? DefaultPeriod);
