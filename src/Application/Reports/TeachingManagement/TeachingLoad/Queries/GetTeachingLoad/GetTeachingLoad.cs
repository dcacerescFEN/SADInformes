using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.TeachingManagement.TeachingLoad.Common;
using Domain.Common;
using Domain.Entities.Sad.Sp;

namespace Application.Reports.TeachingManagement.TeachingLoad.Queries.GetTeachingLoad;

public sealed record GetTeachingLoad(string? From, string? To, string? Department, int? Hours, string? Ranks)
    : IRequest<ApiResponse<TeachingLoadReportDTO>>;

public sealed class GetTeachingLoadHandler(ISadContextProcedures procedures, IAuthService auth, IApiResponseService responses)
    : IRequestHandler<GetTeachingLoad, ApiResponse<TeachingLoadReportDTO>>
{
    public async Task<ApiResponse<TeachingLoadReportDTO>> Handle(GetTeachingLoad request, CancellationToken cancellationToken)
    {
        var from = request.From?.Trim();
        var to = request.To?.Trim();
        if (!IsPeriod(from) || !IsPeriod(to) || string.CompareOrdinal(from, to) > 0)
            throw new ArgumentException("Selecciona un rango de períodos válido.");

        var department = request.Department?.Trim();
        if (string.IsNullOrEmpty(department) || department.Length > 100 || department.Any(char.IsControl))
            throw new ArgumentException("Selecciona un departamento válido.");

        var hours = request.Hours ?? 0;
        if (hours is not (0 or 22))
            throw new ArgumentException("Selecciona un filtro de horas válido.");

        var selection = TeachingLoadRanks.Parse(request.Ranks);
        var departments = await TeachingLoadDepartments.ForCurrentUser(procedures, auth, cancellationToken);
        var authorizedDepartment = departments.FirstOrDefault(row =>
            string.Equals(row.Departamento?.Trim(), department, StringComparison.OrdinalIgnoreCase))?.Departamento?.Trim();
        if (authorizedDepartment is null)
            throw new UnauthorizedAccessException();

        var data = await procedures.SpRec_Docentes_CargasAsync(
            from, to, authorizedDepartment, hours, cancellationToken: cancellationToken) ?? [];
        var rows = data.Where(row => TeachingLoadRanks.Includes(row, selection)).Select(Map).ToArray();
        var qualified = rows.Count(row => row.Accreditation is "AQ" or "PQ");
        var other = rows.Count(row => row.Accreditation == "O");

        return responses.Success(new TeachingLoadReportDTO(
            rows,
            [
                new("Pregrado", rows.Sum(row => row.UndergraduateLoad ?? 0), rows.Sum(row => row.UndergraduateOutsideLoad ?? 0)),
                new("Postgrado Full-Time", rows.Sum(row => row.FullTimeLoad ?? 0), rows.Sum(row => row.FullTimeOutsideLoad ?? 0)),
                new("Postgrado Executive", rows.Sum(row => row.ExecutiveLoad ?? 0), rows.Sum(row => row.ExecutiveOutsideLoad ?? 0)),
            ],
            Ratio(qualified, qualified + other),
            Ratio(rows.Count(row => TeachingLoadRanks.IsRankedProfessor(row.Rank)), rows.Length)));
    }

    private static bool IsPeriod(string? value) =>
        value is { Length: 5 } && value[..4].All(char.IsAsciiDigit) && char.IsAsciiLetterOrDigit(value[4]);

    private static decimal? Ratio(int numerator, int denominator) =>
        denominator == 0 ? null : (decimal)numerator / denominator;

    private static TeachingLoadRowDTO Map(SpRecDocentesCargasResult row) => new(
        row.Nombre_Profesor, row.Departamento, row.Categoria, row.Nombramiento, row.Horas, row.AQ_PQ?.Trim().ToUpperInvariant(),
        row.CCAPregrado, row.CFCAPregrado, row.Eva134Pregrado, row.Eva12Pregrado,
        row.CCAPostgradoFull, row.CFCAPostgradoFull, row.Eva134PostgradoFull, row.Eva12PostgradoFull,
        row.CCAPostgradoExec, row.CFCAPostgradoExec, row.Eva134PostgradoExec, row.Eva12PostgradoExec,
        row.TotalCCA, row.TotalCFCA, row.PrjIsi, row.PrjInternationalNonIsi, row.OCI,
        row.PrjIsi + row.PrjInternationalNonIsi + row.OCI);
}
