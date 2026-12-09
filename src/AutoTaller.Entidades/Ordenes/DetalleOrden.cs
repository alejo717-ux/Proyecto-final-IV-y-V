namespace AutoTaller.Entidades.Ordenes;

/// <summary>
/// Tabla detalle_orden: una línea de servicio O de repuesto (nunca las dos).
/// PrecioUnitario queda congelado al momento de agregar la línea.
/// No hereda EntidadBase porque la tabla no tiene activo ni actualizado_en.
/// </summary>
public class DetalleOrden
{
    public int Id { get; set; }
    public int OrdenId { get; set; }
    public int? ServicioId { get; set; }
    public int? RepuestoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public DateTime CreadoEn { get; set; }

    /// <summary>Cantidad × precio congelado. Solo lectura: no es columna.</summary>
    public decimal Importe => Cantidad * PrecioUnitario;
}
