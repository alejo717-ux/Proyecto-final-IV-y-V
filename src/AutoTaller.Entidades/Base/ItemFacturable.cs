namespace AutoTaller.Entidades.Base;

public abstract class ItemFacturable : EntidadBase
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public abstract decimal CalcularPrecioVenta();
}
