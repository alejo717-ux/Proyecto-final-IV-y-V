using AutoTaller.Entidades.Alertas;

namespace AutoTaller.Negocio.Contratos;

/// <summary>
/// Una regla revisa una situación del taller y devuelve las alertas que tocan.
/// Implementaciones: ReglaStockBajo (E3) y ReglaMantenimientoProximo (E2).
/// MotorAlertas las recibe todas como IEnumerable&lt;IReglaAlerta&gt; y las ejecuta
/// con la misma llamada (polimorfismo / patrón Strategy).
/// </summary>
public interface IReglaAlerta
{
    // Cada alerta debe traer Tipo, Mensaje y una Clave única por situación,
    // p. ej. "MANTENIMIENTO_PROXIMO:vehiculo:7".
    Task<IEnumerable<Alerta>> Evaluar();
}
