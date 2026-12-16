using System.Globalization;
using AutoTaller.Negocio.Ordenes;

namespace AutoTaller.Negocio.Reportes;

/// <summary>
/// GET /api/reportes/ingresos → órdenes ENTREGADAS en el rango (por fecha de entrega),
/// con subtotal, ITBMS, total y una fila final con la suma.
/// </summary>
public sealed class ReporteIngresos : ReporteBase
{
    private readonly OrdenServicio _ordenes;

    public ReporteIngresos(OrdenServicio ordenes) => _ordenes = ordenes;

    public override string Codigo => "ingresos";
    protected override string Titulo => "Ingresos por órdenes entregadas";
    protected override IReadOnlyList<string> Encabezados =>
    [
        "Orden", "Fecha entrega", "Placa", "Cliente", "Subtotal", "ITBMS", "Total"
    ];

    protected override async Task<IReadOnlyList<IReadOnlyList<string>>> ObtenerFilas(DateTime? desde, DateTime? hasta)
    {
        var entregadas = (await _ordenes.ListarParaReporte(desde, hasta, soloEntregadas: true)).ToList();

        var filas = entregadas
            .Select(o => (IReadOnlyList<string>)
            [
                o.Id.ToString(CultureInfo.InvariantCulture),
                o.FechaEntrega?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? "",
                o.Placa ?? "",
                o.ClienteNombre ?? "",
                Dinero(o.Subtotal),
                Dinero(o.Itbms),
                Dinero(o.Total)
            ])
            .ToList();

        filas.Add(
        [
            "TOTAL",
            $"{entregadas.Count} órdenes",
            "",
            "",
            Dinero(entregadas.Sum(o => o.Subtotal)),
            Dinero(entregadas.Sum(o => o.Itbms)),
            Dinero(entregadas.Sum(o => o.Total))
        ]);

        return filas;
    }

    private static string Dinero(decimal valor) =>
        valor.ToString("0.00", CultureInfo.InvariantCulture);
}
