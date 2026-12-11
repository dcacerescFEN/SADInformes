namespace Application.Reports.See.PartTimeProfessors.Queries.GetPartTimeProfessorFilters;

public sealed record PartTimeProfessorFiltersDTO(IReadOnlyList<PartTimeProfessorPeriodDTO> Periods, string? DefaultPeriod);

public sealed record PartTimeProfessorPeriodDTO(string Value, string Text);
