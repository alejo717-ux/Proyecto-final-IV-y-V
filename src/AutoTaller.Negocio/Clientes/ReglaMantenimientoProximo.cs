using AutoTaller.Datos.Clientes;
using AutoTaller.Entidades.Alertas;
using AutoTaller.Entidades.Clientes;
using AutoTaller.Negocio.Contratos;

namespace AutoTaller.Negocio.Clientes;

// Alerta cuando a un vehículo le toca mantenimiento por fecha o por kilometraje.
// Los umbrales (Mantenimiento:AvisoDias y AvisoKm) los aplica VehiculoBD.ListarProximos().
public sealed class ReglaMantenimientoProximo : IReglaAlerta
{
    public const string Tipo = "MANTENIMIENTO_PROXIMO";

    private readonly VehiculoBD vehiculoBD;

    public ReglaMantenimientoProximo(VehiculoBD vehiculoBD)
    {
        this.vehiculoBD = vehiculoBD;
    }

    public async Task<IEnumerable<Alerta>> Evaluar()
    {
        var proximos = await vehiculoBD.ListarProximos();

        return proximos.Select(v => new Alerta
        {
            Tipo = Tipo,
            Clave = $"{Tipo}:vehiculo:{v.Id}",
            Mensaje = ArmarMensaje(v)
        });
    }

    private static string ArmarMensaje(Vehiculo v)
    {
        var datos = new List<string>();

        if (v.ProxMantFecha is DateTime fecha)
            datos.Add($"fecha {fecha:dd/MM/yyyy}");
        if (v.ProxMantKm is int km)
            datos.Add($"{km} km (actual {v.KmActual} km)");

        return $"Mantenimiento próximo: {v.Marca} {v.Modelo} {v.Placa} de {v.ClienteNombre}. " +
               $"Programado: {string.Join(" o ", datos)}.";
    }
}
