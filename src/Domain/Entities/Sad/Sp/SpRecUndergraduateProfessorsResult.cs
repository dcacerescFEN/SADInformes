using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecUndergraduateProfessorsResult
{
    [StringLength(100)]
    public string Nombre1 { get; set; } = default!;
    [StringLength(100)]
    public string Nombre2 { get; set; } = default!;
    [StringLength(100)]
    public string Apellido1 { get; set; } = default!;
    [StringLength(100)]
    public string Apellido2 { get; set; } = default!;
    [StringLength(15)]
    public string? Uname { get; set; }
    [StringLength(29)]
    public string? MailFEN { get; set; }
    [StringLength(255)]
    public string Email_Personal { get; set; } = default!;
    [StringLength(30)]
    public string Catedra { get; set; } = default!;
    [StringLength(2)]
    public string Cod_Seccion { get; set; } = default!;
    [StringLength(1)]
    public string Tipo_Alumno { get; set; } = default!;
}
