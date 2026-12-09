namespace Domain.Entities.Sad.Sp;

public sealed class SpRecOrganismosParticipantesResult
{
    public string? Nombre { get; set; }
    public string? Periodo { get; set; }
    public string? Organismo { get; set; }
    public string? Cargo { get; set; }
    public string? Observaciones { get; set; }
    public string Cod_Persona { get; set; } = default!;
    public string Cod_Alumno { get; set; } = default!;
    public string? Situacion { get; set; }
    public string Carrera { get; set; } = default!;
    public int? UdAprobadas { get; set; }
    public int? UdReprobadas { get; set; }
    public string? PeriodoAnterior { get; set; }
    public decimal? PromedioPeriodoAnterior { get; set; }
    public decimal? PromedioAcumulado { get; set; }
}
