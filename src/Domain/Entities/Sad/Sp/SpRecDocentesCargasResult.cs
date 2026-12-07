using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Sad.Sp;

// The final SELECT is the report result. The publication staging SELECT writes into #Totales.
public sealed class SpRecDocentesCargasResult
{
    public string? Nombre_Profesor { get; set; }
    public string? Departamento { get; set; }
    public string? Nombramiento { get; set; }
    public string? Categoria { get; set; }
    public int? Horas { get; set; }
    public string? AQ_PQ { get; set; }
    public double? CCAPregrado { get; set; }
    public double? CFCAPregrado { get; set; }
    public double? Eva134Pregrado { get; set; }
    public double? Eva12Pregrado { get; set; }
    public double? CCAPostgradoFull { get; set; }
    public double? CFCAPostgradoFull { get; set; }
    public double? Eva134PostgradoFull { get; set; }
    public double? Eva12PostgradoFull { get; set; }
    public double? CCAPostgradoExec { get; set; }
    public double? CFCAPostgradoExec { get; set; }
    public double? Eva134PostgradoExec { get; set; }
    public double? Eva12PostgradoExec { get; set; }
    public double? TotalCCA { get; set; }
    public double? TotalCFCA { get; set; }
    [Column("PRJ ISI")]
    public int PrjIsi { get; set; }
    [Column("PRJ INTERNACIONAL NO ISI")]
    public int PrjInternationalNonIsi { get; set; }
    public int OCI { get; set; }
}
