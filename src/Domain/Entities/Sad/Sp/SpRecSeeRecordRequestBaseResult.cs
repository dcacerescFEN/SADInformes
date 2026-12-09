using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecSeeRecordRequestBaseResult
{
    [StringLength(20)]
    public string Periodo { get; set; } = default!;
    [StringLength(300)]
    public string? Nom_Catedra { get; set; }
    [StringLength(30)]
    public string Cod_Catedra { get; set; } = default!;
    [StringLength(2)]
    public string Cod_Seccion { get; set; } = default!;
    [StringLength(10)]
    public string FechaExamen { get; set; } = default!;
    [StringLength(1)]
    public string FechaExamenManual { get; set; } = default!;
    [StringLength(1)]
    public string FechaTope { get; set; } = default!;
    public int Cantidad { get; set; }
    public int Pendientes { get; set; }
    [StringLength(403)]
    public string? Nombre { get; set; }
    [StringLength(29)]
    public string CorreoFen { get; set; } = default!;
    [StringLength(255)]
    public string CorreoPersonal { get; set; } = default!;
}
