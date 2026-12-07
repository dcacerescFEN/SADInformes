namespace Domain.Entities.Sad.Sp;

public sealed class SpRecAsistenciaProfesorResult
{
    public string? Fecha { get; set; }
    public string Cod_Profesor { get; set; } = null!;
    public string? NombreProfesor { get; set; }
    public string? Catedra { get; set; }
    public int? ClasesProgramadas { get; set; }
    public int? Asistencia { get; set; }
    public decimal? PorcentajeAsistencia { get; set; }
    public string Escuela { get; set; } = null!;
}
