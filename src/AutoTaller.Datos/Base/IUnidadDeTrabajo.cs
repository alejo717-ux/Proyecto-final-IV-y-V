using MySqlConnector;

namespace AutoTaller.Datos.Base;

public interface IUnidadDeTrabajo : IAsyncDisposable
{
    MySqlConnection Conexion { get; }
    MySqlTransaction? TransaccionActual { get; }
    Task IniciarTransaccion();
    Task Confirmar();
    Task Revertir();
}
