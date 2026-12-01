namespace Domain.Entities.Sad.Sp;

/// <summary>Indicadores académicos usados por el informe de comité de permanencia.</summary>
public sealed class SpRecAlumnoIndicadoresTabularResult
{
    public string? Indicador { get; set; }
    public decimal? AproCur { get; set; }
    public decimal? AproRec { get; set; }
    public decimal? AproCurRec { get; set; }
    public decimal? Rep { get; set; }
    public decimal? AproCurRep { get; set; }
    public decimal? AproCurRecRep { get; set; }
    public int? Orden { get; set; }
}
