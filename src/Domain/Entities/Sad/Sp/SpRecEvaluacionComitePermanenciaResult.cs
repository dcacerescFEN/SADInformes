namespace Domain.Entities.Sad.Sp;

/// <summary>Resultado de <c>dbo.spRec_EvaluacionComitePermanencia</c>.</summary>
public sealed class SpRecEvaluacionComitePermanenciaResult
{
    public string? Cod_Alumno { get; set; }
    public string? Cod_Solicitud { get; set; }
    public string? PeriodoCausal { get; set; }
    public string? Nombre { get; set; }
    public string? AnioIngreso { get; set; }
    public string? Tipo_Alumno { get; set; }

    // El procedimiento devuelve estos indicadores como enteros (ISNULL(..., 0)).
    public int? CreditosAprobados { get; set; }
    public int? CreditosReprobados { get; set; }
    public int? PromedioPonderado { get; set; }
    public int? PosicionRelativa { get; set; }
    public int? FR { get; set; }

    public string? MailFen { get; set; }
    public string? MailPersonal { get; set; }
    public string? Resolucion { get; set; }
    public string? Autoridad { get; set; }
    public string? PrimerNombre { get; set; }
    public string? Genero { get; set; }
    public string? FechaComite { get; set; }
    public string? Observacion { get; set; }
    public string? FechaActualizacion { get; set; }
    public string? FechaActualizacionOrdenar { get; set; }
}
