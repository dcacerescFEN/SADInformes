namespace Application.Reports.TeachingManagement.TeachingLoad.Queries.GetTeachingLoad;

public sealed record TeachingLoadRowDTO(
    string? Teacher, string? Department, string? Category, string? Rank, int? Hours, string? Accreditation,
    double? UndergraduateLoad, double? UndergraduateOutsideLoad, double? UndergraduateEval134, double? UndergraduateEval12,
    double? FullTimeLoad, double? FullTimeOutsideLoad, double? FullTimeEval134, double? FullTimeEval12,
    double? ExecutiveLoad, double? ExecutiveOutsideLoad, double? ExecutiveEval134, double? ExecutiveEval12,
    double? TotalLoad, double? TotalOutsideLoad, int PrjIsi, int PrjInternationalNonIsi, int Oci, int Publications);
