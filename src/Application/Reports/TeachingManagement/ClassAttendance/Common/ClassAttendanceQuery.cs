using Application.Common.Interfaces;
using Domain.Entities.Sad.Tables.dbo;
using Microsoft.EntityFrameworkCore;

namespace Application.Reports.TeachingManagement.ClassAttendance.Common;

internal static class ClassAttendanceQuery
{
    public static IQueryable<Sector> Sectors(ISadContext db) =>
        db.Sectores.AsNoTracking().Where(sector => sector.IdSector == 1 || sector.IdSector == 2);

    public static IQueryable<ClassAttendanceActivity> Activities(ISadContext db, ClassAttendanceRange range)
    {
        var sectorCodes = Sectors(db).Where(sector => range.Sector == "TODOS" || sector.CodSector == range.Sector)
            .Select(sector => sector.CodSector);
        var today = DateTime.Today;
        return
            from source in db.Actividades.AsNoTracking().Select(db.FuncionesActividad(modoSalas: 1, modoProfesores: 0))
            let activity = source.Actividad
            join course in db.Cursos on new { activity.Periodo, activity.CodCatedra, activity.CodSeccion }
                equals new { Periodo = (string?)course.Periodo, CodCatedra = (string?)course.CodCatedra, CodSeccion = (string?)course.CodSeccion }
            join subject in db.Catedras on activity.CodCatedra equals subject.CodCatedra
            join unit in db.UnidadesResponsablesCursos on course.Coordinacion equals unit.Coordinacion
            let rooms = source.Salas
            where activity.Desde >= range.From && activity.Hasta < range.Until
                && activity.Eliminada == 0 && (activity.Tipo == "CÁTEDRA" || activity.Tipo == "AYUDANTÍA")
                && subject.NomCatedra != null && !subject.NomCatedra.Contains("(ONLINE)")
                && (!range.CurrentOnly || course.Termino >= today)
                && (range.School == "" || unit.Escuela == range.School)
                && rooms != null && db.Salas.Any(room => sectorCodes.Contains(room.Sector)
                    && ("|" + rooms + "|").Contains("|" + room.CodSala + "|"))
            select new ClassAttendanceActivity
            {
                Id = activity.Id,
                Start = activity.Desde,
                Rooms = rooms!,
                Professor = source.Profesores ?? "",
                Type = activity.Tipo,
                Subject = subject.NomCatedra!,
                Course = activity.CodCatedra + "/" + activity.CodSeccion,
                School = unit.Escuela ?? "",
            };
    }
}

internal sealed class ClassAttendanceActivity
{
    public int Id { get; init; }
    public DateTime Start { get; init; }
    public required string Rooms { get; init; }
    public required string Professor { get; init; }
    public required string Type { get; init; }
    public required string Subject { get; init; }
    public required string Course { get; init; }
    public required string School { get; init; }
}
