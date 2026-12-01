namespace Domain.Entities.Sad.Tables.dbo;

/// <summary>
/// Historial de observaciones del Comité de Permanencia por alumno y período causal.
/// Solo se lee: las observaciones se graban con
/// <c>dbo.spIns_ObservacionComitePermanenciaResolucion</c>.
/// </summary>
public sealed class ComitePermanenciaObservacion
{
    public int IdObservacion { get; set; }
    public string? CodSolicitud { get; set; }
    public string CodAlumno { get; set; } = "";
    public string PeriodoCausal { get; set; } = "";
    public string? Observacion { get; set; }
    public string? UsuarioGraba { get; set; }
    public DateTime? FechaGraba { get; set; }
}
