using AutoTaller.Entidades.Base;

namespace AutoTaller.Entidades.Servicios;

public class ServicioTaller : ItemFacturable
{
    public decimal Precio { get; set; }

    // Cada cuántos km / meses se repite el servicio (null = no es periódico)
    public int? IntervaloKm { get; set; }
    public int? IntervaloMeses { get; set; }

    // Polimorfismo: el servicio se vende a su precio fijo
    public override decimal CalcularPrecioVenta() => Precio;
}
