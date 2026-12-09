using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.DocenciaWeb.Sp;

public sealed class SpRecFormularioSaludResult
{
    [StringLength(20)]
    public string Cod_Persona { get; set; } = default!;

    [StringLength(302)]
    public string? Nombre { get; set; }

    [StringLength(10)]
    public string? Peso { get; set; }

    [StringLength(20)]
    public string? Estatura { get; set; }

    [StringLength(50)]
    public string? Prevision { get; set; }

    [StringLength(50)]
    public string? PrevisionDetalle { get; set; }

    [StringLength(50)]
    public string? NombreContacto { get; set; }

    [StringLength(20)]
    public string? NumeroContacto { get; set; }

    [StringLength(60)]
    public string? TrasladarHospital { get; set; }

    [StringLength(59)]
    public string? TrasladarClinica { get; set; }

    [StringLength(2)]
    public string Diabetes { get; set; } = default!;

    [StringLength(14)]
    public string DiabetesSiNo { get; set; } = default!;

    [StringLength(2)]
    public string Hipertension { get; set; } = default!;

    [StringLength(14)]
    public string HipertensionSiNo { get; set; } = default!;

    [StringLength(2)]
    public string Colesterol { get; set; } = default!;

    [StringLength(14)]
    public string ColesterolSiNo { get; set; } = default!;

    [StringLength(2)]
    public string Sobrepeso { get; set; } = default!;

    [StringLength(14)]
    public string SobrepesoSiNo { get; set; } = default!;

    [StringLength(2)]
    public string EnfermedadFamiliar { get; set; } = default!;

    [StringLength(50)]
    public string? EnfermedadFamiliarDetalle { get; set; }

    [StringLength(11)]
    public string Alcohol { get; set; } = default!;

    [StringLength(8)]
    public string Fuma { get; set; } = default!;

    [StringLength(10)]
    public string Drogas { get; set; } = default!;

    [StringLength(2)]
    public string EnfermedadImportante { get; set; } = default!;

    [StringLength(100)]
    public string? EnfermedadImportanteDetalle { get; set; }

    [StringLength(2)]
    public string Alergia { get; set; } = default!;

    [StringLength(50)]
    public string? AlergiaDetalle { get; set; }

    [StringLength(2)]
    public string Cirugia { get; set; } = default!;

    [StringLength(100)]
    public string? CirugiaDetalle { get; set; }

    [StringLength(2)]
    public string Antecedentes { get; set; } = default!;

    [StringLength(50)]
    public string? AntecedentesDetalles { get; set; }

    [StringLength(2)]
    public string Medicamentos { get; set; } = default!;

    [StringLength(50)]
    public string? MedicamentosDetalle { get; set; }

    [StringLength(18)]
    public string DolorPecho { get; set; } = default!;

    [StringLength(17)]
    public string FaltaAire { get; set; } = default!;

    [StringLength(22)]
    public string Cansacio { get; set; } = default!;

    [StringLength(15)]
    public string Taquicardia { get; set; } = default!;

    [StringLength(25)]
    public string PerdidaConciencia { get; set; } = default!;
}
