using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecTipoCargaAuditoriaResult
{
    [StringLength(50)]
    public string? Periodo { get; set; }
    [StringLength(30)]
    public string Cod_Catedra { get; set; } = default!;
    [StringLength(300)]
    public string? Nom_Catedra { get; set; }
    [StringLength(300)]
    public string? Nom_Catedra_Ingles { get; set; }
    [StringLength(50)]
    public string? Cod_Seccion { get; set; }
    [StringLength(4)]
    public string TieneCargaAntiguo { get; set; } = default!;
    [StringLength(4)]
    public string TieneCargaNuevo { get; set; } = default!;
    [StringLength(50)]
    public string? Usuario_Mod { get; set; }
    public DateTime? Fecha_Mod { get; set; }
    [StringLength(50)]
    public string? Cod_Profesor { get; set; }
    [StringLength(302)]
    public string? Nombre_Apellidos { get; set; }
}
