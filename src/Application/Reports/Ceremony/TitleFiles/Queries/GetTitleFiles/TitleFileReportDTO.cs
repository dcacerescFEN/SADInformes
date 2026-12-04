namespace Application.Reports.Ceremony.TitleFiles.Queries.GetTitleFiles;

public sealed record TitleFileReportDTO(
    int Option, string Career, string Mention, string Period,
    IReadOnlyList<TitleFileRowDTO> Rows);
