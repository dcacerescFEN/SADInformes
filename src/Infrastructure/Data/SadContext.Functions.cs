using System.Linq.Expressions;
using Application.Common.Interfaces;
using Domain.Entities.Sad.Tables.dbo;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public partial class SadContext
{
    public static string? ActividadSalas(int? actividad, int? modo) => throw new NotSupportedException();

    public static string? ProfesoresCurso(string? periodo, string? catedra, string? seccion, int? modo) =>
        throw new NotSupportedException();

    public Expression<Func<Actividade, ActividadFunciones>> FuncionesActividad(int modoSalas, int modoProfesores) =>
        activity => new ActividadFunciones
        {
            Actividad = activity,
            Salas = ActividadSalas(activity.Id, modoSalas),
            Profesores = ProfesoresCurso(activity.Periodo, activity.CodCatedra, activity.CodSeccion, modoProfesores),
        };

    private static void ConfigureFunctions(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDbFunction(typeof(SadContext).GetMethod(nameof(ActividadSalas))!)
            .HasName("ActividadSalas").HasSchema("dbo");
        modelBuilder.HasDbFunction(typeof(SadContext).GetMethod(nameof(ProfesoresCurso))!)
            .HasName("ProfesoresCurso").HasSchema("dbo");
    }
}
