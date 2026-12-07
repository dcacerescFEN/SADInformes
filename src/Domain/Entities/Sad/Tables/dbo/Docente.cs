namespace Domain.Entities.Sad.Tables.dbo;

public sealed class Docente
{
    public string CodPersona { get; set; } = null!;
    public string Jerarquia { get; set; } = null!;
    public string? Departamento { get; set; }
    public string? DepartamentoVigente { get; set; }
}
