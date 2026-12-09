using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;
using static Application.Reports.Others.SportsTeamStudents.Common.SportsTeamStudentFilters;

namespace Application.Reports.Others.SportsTeamStudents.Queries.GetSportsTeamStudents;

public sealed record GetSportsTeamStudents(string? Period, string? Team) : IRequest<ApiResponse<SportsTeamStudentsDTO>>;

public sealed class GetSportsTeamStudentsHandler(
    ISadContextProcedures procedures, IStudentPhotoSettings photos, IApiResponseService responses)
    : IRequestHandler<GetSportsTeamStudents, ApiResponse<SportsTeamStudentsDTO>>
{
    public async Task<ApiResponse<SportsTeamStudentsDTO>> Handle(GetSportsTeamStudents request, CancellationToken ct)
    {
        const string invalidPeriod = "Seleccione un período válido.";
        const string invalidTeam = "Seleccione una selección deportiva válida.";
        var period = Value(request.Period, AllPeriods, invalidPeriod);
        var team = Value(request.Team, AllTeams, invalidTeam);
        if (period != AllPeriods && !(await Periods(procedures, ct)).Contains(period, StringComparer.Ordinal))
            throw new ArgumentException(invalidPeriod);
        if (team != AllTeams && !(await Teams(procedures, ct)).Contains(team, StringComparer.Ordinal))
            throw new ArgumentException(invalidTeam);

        var defaultPhoto = photos.BaseUrl + "perfilNN.jpg";
        var results = await procedures.SpRec_SeleccionadosDeportivosAsync(period, team, cancellationToken: ct);
        var rows = results.Select(row => new SportsTeamStudentRowDTO(
            row.Nombre, string.IsNullOrWhiteSpace(row.Cod_Persona)
                ? defaultPhoto : photos.BaseUrl + Uri.EscapeDataString(row.Cod_Persona.Trim()) + ".jpg",
            row.Periodo, row.Seleccion, row.Cod_Alumno.Trim(), row.Carrera, row.Situacion,
            row.UdAprobadas, row.UdReprobadas, row.PeriodoAnterior,
            VisibleAverage(row.PromedioPeriodoAnterior), VisibleAverage(row.PromedioAcumulado))).ToArray();
        return responses.Success(new SportsTeamStudentsDTO(rows, defaultPhoto));
    }

    private static decimal? VisibleAverage(decimal? average) =>
        average is decimal value && Math.Round(value, 1, MidpointRounding.AwayFromZero) == 0 ? null : average;
}
