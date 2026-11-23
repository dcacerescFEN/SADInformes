namespace Domain.Entities.Sad.Sp;

/// <summary>Resultado de <c>dbo.spRec_AlumnosCausalEliminacion</c>.</summary>
public sealed class SpRecAlumnosCausalEliminacionResult
{
    public string? Nombre { get; set; }
    public string? Situacion { get; set; }
    public string? Cod_Alumno { get; set; }
    public string? Decreto { get; set; }
    public string? Tipo_Alumno { get; set; }
    public string? TipoUnidad { get; set; }
    public string? Cod_SitAcademica { get; set; }
    public string? Motivo { get; set; }
    public string? Sem_Ingreso { get; set; }
    public string? TercerSemestre { get; set; }
    public int? AproboMenosUdPrimerSem { get; set; }
    public int? AproboMenosUdPrimerAño { get; set; }
    public int? AproboMenosUdSemVerano { get; set; }
    public int? AproboMenosUdSemNormal { get; set; }
    public int? Reprobo2Vez { get; set; }
    public int? Reprobo3Vez { get; set; }
    public int? Reprobo4vez { get; set; }
    public int? ReproboMas100Ud { get; set; }
    public int? Ausencia { get; set; }
    public int? MasDe8Años { get; set; }
    public int? AproboMenosUdNuevasSemestre { get; set; }
    public bool Confirmado { get; set; }
    public string? Responsable { get; set; }
    public string? FechaConfirma { get; set; }
}
