using System.Globalization;
using AutoTaller.Negocio.Ordenes;

namespace AutoTaller.Negocio.Reportes;

/// <summary>
/// GET /api/reportes/ordenes → órdenes por estado y fecha de ingreso, con un resumen por estado.
/// </summary>
public sealed class ReporteOrdenes : ReporteBase
{
    private readonly OrdenServicio _ordenes;

    public ReporteOrdenes(OrdenServicio ordenes) => _ordenes = ordenes;

    public override string Codigo => "ordenes";
    protected override string Titulo => "Órdenes de trabajo por estado";
    protected override IReadOnlyList<string> Encabezados =>
    [
        "Orden", "Estado", "Fecha ingreso", "Fecha entrega", "Placa", "Vehículo",
        "Cliente", "Mecánico", "Subtotal", "ITBMS", "Total"
    ];

    protected override async Task<IReadOnlyList<IReadOnlyList<string>>> ObtenerFilas(DateTime? desde, DateTime? hasta)
    {
        var ordenes = (await _ordenes.ListarParaReporte(desde, hasta, soloEntregadas: false)).ToList();

        var filas = ordenes
            .Select(o => (IReadOnlyList<string>)
            [
                o.Id.ToString(CultureInfo.InvariantCulture),
                o.Estado.ToString(),
                o.FechaIngreso.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                o.FechaEntrega?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? "",
                o.Placa ?? "",
                o.VehiculoDescripcion ?? "",
                o.ClienteNombre ?? "",
                o.MecanicoNombre ?? "Sin asignar",
                Dinero(o.Subtotal),
                Dinero(o.Itbms),
                Dinero(o.Total)
            ])
            .ToList();

        filas.Add([]);
        filas.Add(["Resumen", "Estado", "Órdenes", "", "", "", "", "", "", "", "Total"]);

        foreach (var grupo in ordenes.GroupBy(o => o.Estado).OrderBy(g => g.Key))
        {
            filas.Add(
            [
                "",
                grupo.Key.ToString(),
                grupo.Count().ToString(CultureInfo.InvariantCulture),
                "",
                "",
                "",
                "",
                "",
                "",
                "",
                Dinero(grupo.Sum(o => o.Total))
            ]);
        }

        return filas;
    }

    private static string Dinero(decimal valor) =>
        valor.ToString("0.00", CultureInfo.InvariantCulture);
}
