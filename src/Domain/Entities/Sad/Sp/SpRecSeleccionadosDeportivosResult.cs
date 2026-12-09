using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecSeleccionadosDeportivosResult
{
    [StringLength(100)]
    public string? Nombre { get; set; }
    [StringLength(50)]
    public string? Periodo { get; set; }
    [StringLength(50)]
    public string? Seleccion { get; set; }
    [StringLength(20)]
    public string Cod_Persona { get; set; } = default!;
    [StringLength(20)]
    public string Cod_Alumno { get; set; } = default!;
    [StringLength(30)]
    public string Carrera { get; set; } = default!;
    [StringLength(76)]
    public string Situacion { get; set; } = default!;
    public int? UdAprobadas { get; set; }
    public int? UdReprobadas { get; set; }
    [StringLength(5)]
    public string PeriodoAnterior { get; set; } = default!;
    [Column(TypeName = "decimal(5,3)")]
    public decimal? PromedioPeriodoAnterior { get; set; }
    [Column(TypeName = "decimal(5,3)")]
    public decimal? PromedioAcumulado { get; set; }
}
