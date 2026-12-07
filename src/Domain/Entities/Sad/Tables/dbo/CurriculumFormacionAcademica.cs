namespace Domain.Entities.Sad.Tables.dbo;

public sealed class CurriculumFormacionAcademica
{
    public int FormacionAcademicaId { get; set; }
    public string? CodPersona { get; set; }
    public string? CargoNombre { get; set; }
    public int? CargoTipoId { get; set; }
    public int? EstadoId { get; set; }
}
