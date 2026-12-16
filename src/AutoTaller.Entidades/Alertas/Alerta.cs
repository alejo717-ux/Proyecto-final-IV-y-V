namespace AutoTaller.Entidades.Alertas;

// No hereda EntidadBase: la tabla alertas no tiene activo ni actualizado_en.
public class Alerta
{
    public int Id { get; set; }

    // STOCK_BAJO o MANTENIMIENTO_PROXIMO
    public string Tipo { get; set; } = string.Empty;

    public string Mensaje { get; set; } = string.Empty;

    // Identifica de qué trata la alerta, p. ej. "STOCK_BAJO:repuesto:12".
    // Sirve para no repetir la misma alerta mientras siga sin leer.
    public string Clave { get; set; } = string.Empty;

    public bool Leida { get; set; }
    public DateTime CreadoEn { get; set; }
}
