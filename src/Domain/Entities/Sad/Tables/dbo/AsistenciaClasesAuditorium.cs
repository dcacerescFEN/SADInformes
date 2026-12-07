namespace Domain.Entities.Sad.Tables.dbo;

public sealed class AsistenciaClasesAuditorium
{
    public int IdActividad { get; set; }
    public bool? Asistencia { get; set; }
    public string? Observaciones { get; set; }
    public string? Usuario { get; set; }
    public DateTime Fecha { get; set; }
}
