namespace Domain.Entities.Sad.Tables.dbo;

public sealed class CursoProfesor
{
    public string Periodo { get; set; } = null!;
    public string CodCatedra { get; set; } = null!;
    public string CodSeccion { get; set; } = null!;
    public string CodProfesor { get; set; } = null!;
    public string Tipo { get; set; } = null!;
    public double? HorasDedicadas { get; set; }
}
