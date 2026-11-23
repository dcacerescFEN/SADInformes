namespace Domain.Entities.Sad.Sp;

/// <summary>Resultado de <c>dbo.spRec_AuditoriaCausalEliminacion</c>.</summary>
public sealed class SpRecAuditoriaCausalEliminacionResult
{
    public string? Cod_Alumno { get; set; }
    public string? Nombre { get; set; }
    public string? Carrera { get; set; }
    public string? SituacionAcademica { get; set; }
    public string? PeriodoCausal { get; set; }
    public string? EstadoAuditoria { get; set; }
    public string? UsuarioConfirma { get; set; }
    public string? FechaConfirma { get; set; }
}
