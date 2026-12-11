using Application.Common.Interfaces;
using Application.Common.Mediator;
using Application.Reports.Others.StudentAthletes.Common;
using Application.Reports.Others.StudentAthletes.Queries.GetStudentAthletes;
using Domain.Common;

namespace Application.Reports.Others.StudentAthletes.Queries.GetAcademicStudentAthletes;

public sealed record GetAcademicStudentAthletes(string? Period, int? DisciplineId) : IRequest<ApiResponse<AcademicStudentAthletesDTO>>;

public sealed class GetAcademicStudentAthletesHandler(
    ISadContext context, ISadContextProcedures procedures, IStudentPhotoSettings photos, IApiResponseService responses)
    : IRequestHandler<GetAcademicStudentAthletes, ApiResponse<AcademicStudentAthletesDTO>>
{
    public async Task<ApiResponse<AcademicStudentAthletesDTO>> Handle(GetAcademicStudentAthletes request, CancellationToken ct)
    {
        var (period, discipline) = await StudentAthleteCatalog.ValidateSelection(context, request.Period, request.DisciplineId, ct);
        var defaultPhoto = photos.BaseUrl + "perfilNN.jpg";
        var results = await procedures.SpRec_InformeAlumnosDeportistasAcademicoAsync(period, request.DisciplineId, cancellationToken: ct);
        var rows = results.Select(row =>
        {
            var rut = row.Rut.Trim();
            var photo = rut.Length == 0 ? defaultPhoto : photos.BaseUrl + Uri.EscapeDataString(rut) + ".jpg";
            var athlete = new StudentAthleteRowDTO(row.FirstLastName, row.SecondLastName, row.Name, photo,
                rut, row.StudentCode.Trim(), row.Career, row.Sport, row.EntryType, row.AthleticLevel, row.Email);
            return new AcademicStudentAthleteRowDTO(athlete, row.LoadedCredits, row.PassedCredits,
                row.FailedCredits, row.RepeatedCourses, row.PermanenceRequests);
        }).ToArray();
        var uniqueStudents = rows.Select(row => row.Athlete.StudentCode).Distinct(StringComparer.OrdinalIgnoreCase).Count();
        return responses.Success(new AcademicStudentAthletesDTO(rows, uniqueStudents, defaultPhoto, discipline,
            StudentAthleteCatalog.PeriodLabel(period)));
    }
}
