namespace Domain.Entities.Sad.Sp;

public sealed class SpRecPublicationMasterResult
{
    public int Id_Publicacion { get; set; }
    public string? Titulo { get; set; }
    public string? Journal { get; set; }
    public string? Año { get; set; }
    public string? Autores { get; set; }
    public string Detalle { get; set; } = "";
    public string Pic { get; set; } = "";
    public string Stics { get; set; } = "";
    public bool? Forthcoming { get; set; }
    public string EstadoEnvio { get; set; } = "";
}
