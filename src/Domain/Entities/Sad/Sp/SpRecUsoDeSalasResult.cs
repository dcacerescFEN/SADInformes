namespace Domain.Entities.Sad.Sp;

public sealed class SpRecUsoDeSalasResult
{
    public DateTime Fecha { get; set; }
    public string? Catedra { get; set; }
    public string Tipo { get; set; } = null!;
    public string Sala { get; set; } = null!;
    public int? ClasesProgramadas { get; set; }
    public int? Asistencia { get; set; }
    public decimal? PorcentajeAsistencia { get; set; }
    public string Escuela { get; set; } = null!;
}
