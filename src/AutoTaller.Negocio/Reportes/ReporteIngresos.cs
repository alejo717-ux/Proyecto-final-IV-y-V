using System.Globalization;
using AutoTaller.Negocio.Ordenes;

namespace AutoTaller.Negocio.Reportes;

/// <summary>
/// GET /api/reportes/ingresos → órdenes ENTREGADAS en el rango (por fecha de entrega),
/// con subtotal, ITBMS, total y una fila final con la suma.
/// Mismo contrato de ReporteBase que ReporteOrdenes.
/// </summary>
public class ReporteIngresos : ReporteBase
{
    private readonly OrdenServicio _ordenes;

    public ReporteIngresos(OrdenServicio ordenes) => _ordenes = ordenes;

    public override string Codigo => "ingresos";
    protected override string Titulo => "Ingresos por órdenes entregadas";
    protected override string[] Encabezados => new[]
    {
        "Orden", "Fecha entrega", "Placa", "Cliente", "Subtotal", "ITBMS", "Total"
    };

    protected override async Task<IEnumerable<string[]>> Filas(DateTime? desde, DateTime? hasta)
    {
        var entregadas = await _ordenes.ListarParaReporte(desde, hasta, soloEntregadas: true);
        var filas = entregadas.Select(o => new[]
        {
            o.Id.ToString(),
            o.FechaEntrega?.ToString("yyyy-MM-dd HH:mm") ?? "",
            o.Placa ?? "", o.ClienteNombre ?? "",
            Dinero(o.Subtotal), Dinero(o.Itbms), Dinero(o.Total)
        }).ToList();

        filas.Add(new[]
        {
            "TOTAL", $"{entregadas.Count} órdenes", "", "",
            Dinero(entregadas.Sum(o => o.Subtotal)),
            Dinero(entregadas.Sum(o => o.Itbms)),
            Dinero(entregadas.Sum(o => o.Total))
        });
        return filas;
    }

    private static string Dinero(decimal valor) => valor.ToString("0.00", CultureInfo.InvariantCulture);
}
