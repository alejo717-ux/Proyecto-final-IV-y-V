using AutoTaller.Entidades.Base;

namespace AutoTaller.Entidades.Inventario;

public class Repuesto : ItemFacturable
{
    public decimal Costo { get; set; }

    // Porcentaje de ganancia sobre el costo (0 a 500)
    public decimal MargenPct { get; set; } = 30m;

    public int Stock { get; set; }
    public int StockMinimo { get; set; } = 5;

    // Polimorfismo: el repuesto se vende a costo + margen (el servicio, a precio fijo)
    public override decimal CalcularPrecioVenta() =>
        Math.Round(Costo * (1 + MargenPct / 100m), 2, MidpointRounding.AwayFromZero);

    // Solo lectura: viajan en el JSON para que la web y el escritorio los muestren.
    // No se guardan en la base (el precio se calcula siempre a partir del costo).
    public decimal PrecioVenta => CalcularPrecioVenta();
    public bool StockBajo => Stock <= StockMinimo;
}
