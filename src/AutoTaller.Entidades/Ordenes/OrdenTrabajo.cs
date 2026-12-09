using AutoTaller.Entidades.Base;

namespace AutoTaller.Entidades.Ordenes;

/// <summary>
/// Tabla ordenes_trabajo. Hereda Id, Activo, CreadoEn y ActualizadoEn de EntidadBase.
/// Las líneas viajan dentro de la orden (POST y PUT las mandan completas).
/// </summary>
public class OrdenTrabajo : EntidadBase
{
    public int VehiculoId { get; set; }
    public int? MecanicoId { get; set; }
    public EstadoOrden Estado { get; set; } = EstadoOrden.RECIBIDA;
    public int KmIngreso { get; set; }
    public string Problema { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaEntrega { get; set; }
    public List<DetalleOrden> Lineas { get; set; } = new();

    // Los calcula OrdenServicio (no son columnas)
    public decimal Subtotal { get; set; }
    public decimal Itbms { get; set; }
    public decimal Total { get; set; }

    // Vienen del JOIN, solo para mostrar en listas
    public string? Placa { get; set; }
    public string? VehiculoDescripcion { get; set; }
    public string? ClienteNombre { get; set; }
    public string? MecanicoNombre { get; set; }
}
