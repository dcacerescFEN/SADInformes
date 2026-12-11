namespace Domain.Entities.Sad.Tables.dbo;

public sealed class DisciplinaDeportiva
{
    public int DisciplinaId { get; set; }
    public string Nombre { get; set; } = null!;
    public bool Activo { get; set; }
}
