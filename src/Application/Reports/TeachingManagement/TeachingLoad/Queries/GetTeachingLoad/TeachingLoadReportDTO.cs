namespace Application.Reports.TeachingManagement.TeachingLoad.Queries.GetTeachingLoad;

public sealed record TeachingLoadReportDTO(
    TeachingLoadRowDTO[] Rows, TeachingLoadSchoolSummaryDTO[] Schools, decimal? AccreditationRatio, decimal? RankedProfessorRatio);
