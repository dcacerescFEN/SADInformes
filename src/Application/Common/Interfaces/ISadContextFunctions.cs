using System.Linq.Expressions;
using Domain.Entities.Sad.Tables.dbo;

namespace Application.Common.Interfaces;

public interface ISadContextFunctions
{
    Expression<Func<Actividade, ActividadFunciones>> FuncionesActividad(int modoSalas, int modoProfesores);
}

public sealed record ActividadFunciones
{
    public required Actividade Actividad { get; init; }
    public string? Salas { get; init; }
    public string? Profesores { get; init; }
}
