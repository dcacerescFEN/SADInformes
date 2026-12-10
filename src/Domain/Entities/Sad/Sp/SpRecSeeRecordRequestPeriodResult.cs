using System.ComponentModel.DataAnnotations;

namespace Domain.Entities.Sad.Sp;

public sealed class SpRecSeeRecordRequestPeriodResult
{
    [StringLength(20)]
    public string Periodo { get; set; } = default!;
}
