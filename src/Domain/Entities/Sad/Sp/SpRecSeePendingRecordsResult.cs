using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecSeePendingRecordsResult
{
    [StringLength(20)]
    public string Periodo { get; set; } = default!;
    [StringLength(30)]
    public string Cod_Catedra { get; set; } = default!;
    [StringLength(2)]
    public string Cod_Seccion { get; set; } = default!;
    [Column("Nombre Catedra")]
    [StringLength(300)]
    public string? NombreCatedra { get; set; }
    public int CantidadPendiente { get; set; }
    public int CantidadNoPendiente { get; set; }
}
