using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.StudentAthletes.Common;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Others.StudentAthletes.Queries.GetStudentAthletes;

public sealed record GetStudentAthletes(string? Period, int? DisciplineId) : IRequest<ApiResponse<StudentAthletesDTO>>;

public sealed class GetStudentAthletesHandler(
    ISadContext context, ISadContextProcedures procedures, IStudentPhotoSettings photos, IApiResponseService responses)
    : IRequestHandler<GetStudentAthletes, ApiResponse<StudentAthletesDTO>>
{
    public async Task<ApiResponse<StudentAthletesDTO>> Handle(GetStudentAthletes request, CancellationToken ct)
    {
        var period = request.Period?.Trim();
        if (period is null || period.Length is < 1 or > 5 ||
            !await StudentAthleteCatalog.Periods(context).AnyAsync(value => value == period, ct))
            throw new ArgumentException("Seleccione un período válido.");

        var discipline = "Todas las disciplinas";
        if (request.DisciplineId is int disciplineId)
        {
            discipline = await StudentAthleteCatalog.Disciplines(context)
                .Where(row => row.DisciplinaId == disciplineId)
                .Select(row => row.Nombre).SingleOrDefaultAsync(ct)
                ?? throw new ArgumentException("Seleccione una disciplina válida.");
        }

        var defaultPhoto = photos.BaseUrl + "perfilNN.jpg";
        var results = await procedures.SpRec_InformeAlumnosDeportistasAsync(period, request.DisciplineId, cancellationToken: ct);
        var rows = results.Select(row => new StudentAthleteRowDTO(
            row.FirstLastName, row.SecondLastName, row.Name,
            string.IsNullOrWhiteSpace(row.Rut) ? defaultPhoto : photos.BaseUrl + Uri.EscapeDataString(row.Rut.Trim()) + ".jpg",
            row.Rut.Trim(), row.StudentCode.Trim(), row.Career, row.Sport, row.EntryType, row.AthleticLevel, row.Email))
            .ToArray();
        var uniqueStudents = rows.Select(row => row.StudentCode).Distinct(StringComparer.OrdinalIgnoreCase).Count();

        return responses.Success(new StudentAthletesDTO(rows, uniqueStudents, defaultPhoto, discipline,
            StudentAthleteCatalog.PeriodLabel(period)));
    }
}
