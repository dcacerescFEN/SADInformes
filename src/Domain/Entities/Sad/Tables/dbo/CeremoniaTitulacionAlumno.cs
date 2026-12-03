namespace Domain.Entities.Sad.Tables.dbo;

/// <summary>Alumno inscrito en una ceremonia de titulación.</summary>
public sealed class CeremoniaTitulacionAlumno
{
    public string Periodo { get; set; } = "";
    public string CodAlumno { get; set; } = "";
    public string Estado { get; set; } = "";
    public string? Notas { get; set; }
    public string? UsuarioFuncionario { get; set; }
    public DateTime? FechaActualizacionFuncionario { get; set; }
}
