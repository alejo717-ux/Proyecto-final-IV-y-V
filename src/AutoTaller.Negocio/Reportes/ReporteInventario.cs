using System.Globalization;
using AutoTaller.Datos.Inventario;
using AutoTaller.Entidades.Inventario;

namespace AutoTaller.Negocio.Reportes;

public sealed class ReporteInventario : ReporteBase
{
    private readonly RepuestoBD repuestoBD;

    public ReporteInventario(RepuestoBD repuestoBD)
    {
        this.repuestoBD = repuestoBD;
    }

    public override string Codigo => "inventario";
    protected override string Titulo => "Reporte de Inventario de Repuestos";
    protected override IReadOnlyList<string> Encabezados =>
    [
        "Id", "Codigo", "Nombre", "Costo", "MargenPct", "PrecioVenta",
        "Stock", "StockMinimo", "StockBajo", "ValorInventario"
    ];

    // El inventario es una foto del momento: desde/hasta no aplican.
    protected override async Task<IReadOnlyList<IReadOnlyList<string>>> ObtenerFilas(DateTime? desde, DateTime? hasta)
    {
        var repuestos = await repuestoBD.Listar(null);

        return repuestos
            .OrderByDescending(r => r.StockBajo)
            .ThenBy(r => r.Nombre)
            .Select(ArmarFila)
            .ToList();
    }

    private static IReadOnlyList<string> ArmarFila(Repuesto r) =>
    [
        r.Id.ToString(CultureInfo.InvariantCulture),
        r.Codigo,
        r.Nombre,
        r.Costo.ToString("0.00", CultureInfo.InvariantCulture),
        r.MargenPct.ToString("0.00", CultureInfo.InvariantCulture),
        r.PrecioVenta.ToString("0.00", CultureInfo.InvariantCulture),
        r.Stock.ToString(CultureInfo.InvariantCulture),
        r.StockMinimo.ToString(CultureInfo.InvariantCulture),
        r.StockBajo ? "SI" : "NO",
        (r.Costo * r.Stock).ToString("0.00", CultureInfo.InvariantCulture)
    ];
}
