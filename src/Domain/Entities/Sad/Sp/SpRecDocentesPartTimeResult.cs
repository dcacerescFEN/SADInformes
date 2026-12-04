using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecDocentesPartTimeResult
{
    public string Cod_Persona { get; set; } = "";
    public string? Nombre { get; set; }
    public string Uname { get; set; } = "";
    [Column("Mail Fen")]
    public string MailFen { get; set; } = "";
    public string E_MAIL { get; set; } = "";
}
