namespace Domain.Entities.Sad.Sp;

public sealed class SpRecFacturacionArancelVeranoResult
{
    public string? Rut { get; set; }
    public string? Nombre { get; set; }
    public string? SegundoNombre { get; set; }
    public string? ApellidoP { get; set; }
    public string? ApellidoM { get; set; }
    public string? Calle { get; set; }
    public string Numero { get; set; } = null!;
    public string? Pais { get; set; }
    public string? Comuna { get; set; }
    public string? Ciudad { get; set; }
    public string CentroCostos { get; set; } = null!;
    public int? Monto { get; set; }
    public string? Glosa { get; set; }
    public string? MedioPago { get; set; }
    public string CodAutorizacion { get; set; } = null!;
    public int? MontoTransferencia { get; set; }
    public string? Fecha { get; set; }
    public string Cod_Alumno { get; set; } = null!;
}
