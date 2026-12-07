namespace Domain.Entities.Sad.Tables.Sad;

public sealed class CatedraPlanEstudio
{
    public int IdCatedra { get; set; }
    public string CodCatedra { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public int IdArea { get; set; }
}
