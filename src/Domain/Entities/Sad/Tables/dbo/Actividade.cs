namespace Domain.Entities.Sad.Tables.dbo;

public sealed class Actividade
{
    public int Id { get; set; }
    public string Tipo { get; set; } = null!;
    public DateTime Desde { get; set; }
    public DateTime Hasta { get; set; }
    public string? Periodo { get; set; }
    public string? CodCatedra { get; set; }
    public string? CodSeccion { get; set; }
    public int? Eliminada { get; set; }
}
