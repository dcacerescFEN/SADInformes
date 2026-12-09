namespace Application.Reports.NexoComunicacion.UndergraduateProfessors.Queries.GetUndergraduateProfessorFilters;

public sealed record UndergraduateProfessorFiltersDTO(IReadOnlyList<string> Periods, string? DefaultPeriod);
