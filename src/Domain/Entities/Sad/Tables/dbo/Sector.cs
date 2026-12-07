namespace Domain.Entities.Sad.Tables.dbo;

public sealed class Sector
{
    public int IdSector { get; set; }
    public string CodSector { get; set; } = null!;
    public string NombreSector { get; set; } = null!;
    public bool Estado { get; set; }
}
