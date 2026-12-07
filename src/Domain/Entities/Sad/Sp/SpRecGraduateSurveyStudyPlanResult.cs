using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecGraduateSurveyStudyPlanResult
{
    [Column("Primera Preferencia")]
    public string? PrimeraPreferencia { get; set; }

    [Column("Segunda Preferencia")]
    public string? SegundaPreferencia { get; set; }

    [Column("Tercera Preferencia")]
    public string? TerceraPreferencia { get; set; }
}
