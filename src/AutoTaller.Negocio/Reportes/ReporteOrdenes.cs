using System.Globalization;
using AutoTaller.Negocio.Ordenes;

namespace AutoTaller.Negocio.Reportes;

/// <summary>
/// GET /api/reportes/ordenes → órdenes por estado y fecha de ingreso, con un resumen por estado.
/// Se apoya en el contrato de ReporteBase (E1):
///   public abstract string Codigo { get; }
///   protected abstract string Titulo { get; }
///   protected abstract string[] Encabezados { get; }
///   protected abstract Task&lt;IEnumerable&lt;string[]&gt;&gt; Filas(DateTime? desde, DateTime? hasta);
/// Si E1 lo publica con otros nombres, solo cambian las firmas de abajo.
/// </summary>
public class ReporteOrdenes : ReporteBase
{
    private readonly OrdenServicio _ordenes;

    public ReporteOrdenes(OrdenServicio ordenes) => _ordenes = ordenes;

    public override string Codigo => "ordenes";
    protected override string Titulo => "Órdenes de trabajo por estado";
    protected override string[] Encabezados => new[]
    {
        "Orden", "Estado", "Fecha ingreso", "Fecha entrega", "Placa", "Vehículo",
        "Cliente", "Mecánico", "Subtotal", "ITBMS", "Total"
    };

    protected override async Task<IEnumerable<string[]>> Filas(DateTime? desde, DateTime? hasta)
    {
        var ordenes = await _ordenes.ListarParaReporte(desde, hasta, soloEntregadas: false);
        var filas = ordenes.Select(o => new[]
        {
            o.Id.ToString(), o.Estado.ToString(),
            o.FechaIngreso.ToString("yyyy-MM-dd HH:mm"),
            o.FechaEntrega?.ToString("yyyy-MM-dd HH:mm") ?? "",
            o.Placa ?? "", o.VehiculoDescripcion ?? "", o.ClienteNombre ?? "",
            o.MecanicoNombre ?? "Sin asignar",
            Dinero(o.Subtotal), Dinero(o.Itbms), Dinero(o.Total)
        }).ToList();

        // Resumen: cuántas órdenes y cuánto suma cada estado
        filas.Add(Array.Empty<string>());
        filas.Add(new[] { "Resumen", "Estado", "Órdenes", "", "", "", "", "", "", "", "Total" });
        foreach (var grupo in ordenes.GroupBy(o => o.Estado).OrderBy(g => g.Key))
            filas.Add(new[] { "", grupo.Key.ToString(), grupo.Count().ToString(), "", "", "", "", "", "", "", Dinero(grupo.Sum(o => o.Total)) });

        return filas;
    }

    private static string Dinero(decimal valor) => valor.ToString("0.00", CultureInfo.InvariantCulture);
}
