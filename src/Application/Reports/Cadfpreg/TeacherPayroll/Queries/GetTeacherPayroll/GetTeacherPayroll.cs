using System.Text.RegularExpressions;
using Application.Common.Interfaces;
using Application.Common.Mediator;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.Cadfpreg.TeacherPayroll.Queries.GetTeacherPayroll;

public sealed record GetTeacherPayroll(string? Period) : IRequest<ApiResponse<TeacherPayrollDTO>>;

public sealed class GetTeacherPayrollHandler(ISadContext db, IApiResponseService responses)
    : IRequestHandler<GetTeacherPayroll, ApiResponse<TeacherPayrollDTO>>
{
    private const string SpanishCollation = "Modern_Spanish_CI_AS";
    private const string MissingDepartment = "SIN DATOS";
    private static readonly string[] ExcludedAssignments = ["AYUDANTIA", "COORDINACION", "SUBCOORDINACION"];
    private static readonly string[] ExcludedCourses =
        ["ENMEM010", "ENMEM015", "ENECO016", "ENECO010", "ENECO015", "ENMES020", "ENMEM005"];

    public async Task<ApiResponse<TeacherPayrollDTO>> Handle(GetTeacherPayroll request, CancellationToken ct)
    {
        if (request.Period is not { Length: > 0 and <= 20 } period || !Regex.IsMatch(period, @"\A[A-Za-z0-9-]+\z"))
            throw new ArgumentException("Selecciona un período académico válido.", nameof(request.Period));

        var currentCourses =
            from course in db.CatedrasPlanEstudio
            join area in db.Areas on course.IdArea equals area.IdArea
            where db.PlanesEstudioCatedras.Any(plan => plan.IdCatedra == course.IdCatedra)
            select new
            {
                Code = EF.Functions.Collate(course.CodCatedra, SpanishCollation),
                Name = EF.Functions.Collate(course.Nombre, SpanishCollation),
                Area = EF.Functions.Collate(area.Descripcion, SpanishCollation)
            };
        var historicalCourses =
            from course in db.Catedras
            join area in db.AreasCatedras on course.Area equals area.Area
            select new
            {
                Code = EF.Functions.Collate(course.CodCatedra, SpanishCollation),
                Name = EF.Functions.Collate(course.NomCatedra, SpanishCollation),
                Area = EF.Functions.Collate(area.Descripcion, SpanishCollation)
            };

        var query =
            from assignment in db.CursosProfesores
            join person in db.Personas on assignment.CodProfesor equals person.CodPersona
            join course in db.Cursos on new { assignment.Periodo, assignment.CodCatedra, assignment.CodSeccion }
                equals new { course.Periodo, course.CodCatedra, course.CodSeccion }
            join catalog in currentCourses.Union(historicalCourses)
                on EF.Functions.Collate(assignment.CodCatedra, SpanishCollation) equals catalog.Code
            join teacher in db.Docentes on assignment.CodProfesor equals teacher.CodPersona into teachers
            from teacher in teachers.DefaultIfEmpty()
            where assignment.Periodo == period && !course.Eliminado
                && !ExcludedAssignments.Contains(assignment.Tipo) && !ExcludedCourses.Contains(assignment.CodCatedra)
            orderby assignment.CodProfesor, assignment.CodCatedra, assignment.CodSeccion, assignment.Tipo, catalog.Name, catalog.Area
            select new
            {
                Rut = assignment.CodProfesor,
                person.Nombre1, person.Nombre2, person.Apellido1, person.Apellido2, person.Uname,
                Degree = (
                    from formation in db.FormacionesAcademicas
                    join type in db.TiposCargoAcademico on formation.CargoTipoId equals (int?)type.CargoTipoId
                    where EF.Functions.Collate(person.CodPersona, SpanishCollation) == formation.CodPersona
                        && formation.EstadoId == 2
                    orderby type.Jerarquia descending, formation.FormacionAcademicaId
                    select formation.CargoNombre
                ).FirstOrDefault(),
                Department = teacher == null ? null : teacher.Departamento,
                CurrentDepartment = teacher == null ? null : teacher.DepartamentoVigente,
                Rank = teacher == null ? null : teacher.Jerarquia,
                assignment.Periodo, assignment.CodCatedra, assignment.CodSeccion,
                catalog.Name, catalog.Area, course.Pdcore,
                Hours = assignment.HorasDedicadas ?? 0,
                Classes = db.Clases.Count(slot => slot.Tipo == "CATEDRA" && slot.Periodo == assignment.Periodo
                    && slot.CodCatedra == assignment.CodCatedra && slot.CodSeccion == assignment.CodSeccion)
            };

        var data = await query.ToListAsync(ct);
        var rows = data.GroupBy(row => row.Rut).Select(group =>
        {
            var row = group.First();
            return new TeacherPayrollRowDTO(row.Rut, row.Nombre1, row.Nombre2, row.Apellido1, row.Apellido2,
                string.IsNullOrEmpty(row.Uname) ? "" : row.Uname + "@fen.uchile.cl",
                row.Degree, DepartmentOf(row.CurrentDepartment, row.Department),
                row.Rank is null || Matches(row.Rank, "PENDIENTE") || Matches(row.Rank, "SIN DATOS")
                    ? "PART TIME" : row.Rank, row.Periodo,
                group.Select(item => new TeacherPayrollCourseDTO(item.CodCatedra, item.CodSeccion,
                    item.Name, item.Pdcore == true ? "CORE" : "-", item.Area,
                    Payment(item.Hours, item.Classes), item.Hours, item.Classes == 1 ? "SÍ" : "")).ToArray());
        }).ToArray();
        return responses.Success(new TeacherPayrollDTO(rows));
    }

    private static string DepartmentOf(string? current, string? historical) =>
        current is not null && !Matches(current, MissingDepartment) ? current
            : historical is not null && !Matches(historical, MissingDepartment) ? historical : "PART TIME";

    private static bool Matches(string value, string expected) =>
        string.Equals(value.TrimEnd(), expected, StringComparison.OrdinalIgnoreCase);

    private static string Payment(double hours, int classes) => (hours, classes) switch
    {
        (42, _) or (21, 1) => "COMPLETO",
        (21, > 1) or (10.5, 1) => "MEDIO PAGO",
        (14 or 7, _) => "UN TERCIO DE PAGO",
        _ => "DEFINIDO POR COORDINACIÓN  FINANCIERA"
    };
}
