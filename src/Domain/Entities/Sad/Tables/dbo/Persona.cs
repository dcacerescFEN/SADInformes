namespace Domain.Entities.Sad.Tables.dbo;

public sealed class Persona
{
    public string CodPersona { get; set; } = "";
    public string Nombre1 { get; set; } = "";
    public string? Nombre2 { get; set; }
    public string Apellido1 { get; set; } = "";
    public string? Apellido2 { get; set; }
    public string? Uname { get; set; }
    public string? EMail { get; set; }
    public string? Sexo { get; set; }
    public string? Genero { get; set; }
}
