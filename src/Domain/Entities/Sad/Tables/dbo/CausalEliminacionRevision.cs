namespace Domain.Entities.Sad.Tables.dbo;

/// <summary>Revisión de causales de eliminación por alumno y período.</summary>
public sealed class CausalEliminacionRevision
{
    public int IdCausalEliminacionRevision { get; set; }
    public string CodAlumno { get; set; } = "";
    public string Periodo { get; set; } = "";
    public bool AproboMenosUdPrimerSem { get; set; }
    public bool AproboMenosUdSemNormal { get; set; }
    public bool AproboMenosUdSemVerano { get; set; }
    public bool AproboMenosUdNuevasSemestre { get; set; }
    public bool Reprobo2vez { get; set; }
    public bool Reprobo3vez { get; set; }
    public bool Reprobo4vez { get; set; }
    public bool ReproboMas100Ud { get; set; }
    public bool Ausencia { get; set; }
    public bool MasDe8Anios { get; set; }
    public string? UsuarioConfirma { get; set; }
    public DateTime? FechaConfirma { get; set; }
}
