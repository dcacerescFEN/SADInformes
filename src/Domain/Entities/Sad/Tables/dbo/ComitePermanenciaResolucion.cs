namespace Domain.Entities.Sad.Tables.dbo;

/// <summary>
/// Resolución registrada por el Comité de Permanencia para un alumno y período causal.
/// Solo se lee: la escritura se realiza con
/// <c>dbo.spIns_ComitePermanenciaResolucion</c>.
/// </summary>
public sealed class ComitePermanenciaResolucion
{
    public int IdResolucion { get; set; }
    public string? CodSolicitud { get; set; }
    public string CodAlumno { get; set; } = "";
    public string PeriodoCausal { get; set; } = "";
    public DateTime? FechaComite { get; set; }
    public string? Resolucion { get; set; }
    public string? Autoridad { get; set; }
    public string? UsuarioGraba { get; set; }
    public DateTime? FechaGraba { get; set; }
}
