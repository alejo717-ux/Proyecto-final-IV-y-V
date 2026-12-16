using AutoTaller.Datos.Inventario;
using AutoTaller.Entidades.Alertas;
using AutoTaller.Negocio.Contratos;

namespace AutoTaller.Negocio.Alertas;

// Alerta cuando un repuesto tiene stock <= stock_minimo.
public sealed class ReglaStockBajo : IReglaAlerta
{
    public const string Tipo = "STOCK_BAJO";

    private readonly RepuestoBD repuestoBD;

    public ReglaStockBajo(RepuestoBD repuestoBD)
    {
        this.repuestoBD = repuestoBD;
    }

    public async Task<IEnumerable<Alerta>> Evaluar()
    {
        var bajos = await repuestoBD.ListarBajos();

        return bajos.Select(r => new Alerta
        {
            Tipo = Tipo,
            Clave = $"{Tipo}:repuesto:{r.Id}",
            Mensaje = r.Stock == 0
                ? $"Sin existencias: {r.Nombre} ({r.Codigo}). Stock mínimo: {r.StockMinimo}."
                : $"Stock bajo: {r.Nombre} ({r.Codigo}) tiene {r.Stock} unidad(es). Stock mínimo: {r.StockMinimo}."
        });
    }
}
