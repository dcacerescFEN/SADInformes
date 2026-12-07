namespace Domain.Entities.Sad.Sp;

public sealed class SpRecAlumnosConNotasPendientesResult
{
    public string? Nombre { get; set; }
    public string Cod_Alumno { get; set; } = default!;
    public string Cod_Catedra { get; set; } = default!;
    public string? Nom_Catedra { get; set; }
    public string Cod_Seccion { get; set; } = default!;
    public string? Profesor { get; set; }
    public string? ejecutivo { get; set; }
}
