namespace Domain.Entities.Sad.Tables.dbo;

/// <summary>Créditos reprobados reconocidos que suma el indicador del comité.</summary>
public sealed class ReprobadasReconocida
{
    public string CodAlumno { get; set; } = "";
    public int UdReprobadas { get; set; }
    public int CreditosReprobados { get; set; }
}
