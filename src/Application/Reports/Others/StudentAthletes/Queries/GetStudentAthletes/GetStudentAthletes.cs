using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.StudentAthletes.Common;
using Domain.Common;

namespace Application.Reports.Others.StudentAthletes.Queries.GetStudentAthletes;

public sealed record GetStudentAthletes(string? Period, int? DisciplineId) : IRequest<ApiResponse<StudentAthletesDTO>>;

public sealed class GetStudentAthletesHandler(
    ISadContext context, ISadContextProcedures procedures, IStudentPhotoSettings photos, IApiResponseService responses)
    : IRequestHandler<GetStudentAthletes, ApiResponse<StudentAthletesDTO>>
{
    public async Task<ApiResponse<StudentAthletesDTO>> Handle(GetStudentAthletes request, CancellationToken ct)
    {
        var (period, discipline) = await StudentAthleteCatalog.ValidateSelection(context, request.Period, request.DisciplineId, ct);
        var defaultPhoto = photos.BaseUrl + "perfilNN.jpg";
        var results = await procedures.SpRec_InformeAlumnosDeportistasAsync(period, request.DisciplineId, cancellationToken: ct);
        var rows = results.Select(row =>
        {
            var rut = row.Rut.Trim();
            var photo = rut.Length == 0 ? defaultPhoto : photos.BaseUrl + Uri.EscapeDataString(rut) + ".jpg";
            return new StudentAthleteRowDTO(row.FirstLastName, row.SecondLastName, row.Name, photo,
                rut, row.StudentCode.Trim(), row.Career, row.Sport, row.EntryType, row.AthleticLevel, row.Email);
        }).ToArray();
        var uniqueStudents = rows.Select(row => row.StudentCode).Distinct(StringComparer.OrdinalIgnoreCase).Count();

        return responses.Success(new StudentAthletesDTO(rows, uniqueStudents, defaultPhoto, discipline,
            StudentAthleteCatalog.PeriodLabel(period)));
    }
}
