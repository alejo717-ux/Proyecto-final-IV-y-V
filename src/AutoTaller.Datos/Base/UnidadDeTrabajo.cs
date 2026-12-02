using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Base;

public sealed class UnidadDeTrabajo : ConexionBD, IUnidadDeTrabajo
{
    private MySqlConnection? conexion;
    private MySqlTransaction? transaccion;
    private bool iniciada;

    public MySqlConnection Conexion =>
        conexion ?? throw new InvalidOperationException("La conexión de la unidad de trabajo no ha sido inicializada.");

    public MySqlTransaction? TransaccionActual => transaccion;

    public UnidadDeTrabajo(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
        : base(configuracion, nombreConexion)
    {
    }

    public async Task IniciarTransaccion()
    {
        if (iniciada)
            return;

        conexion = await AbrirConexion();
        transaccion = await conexion.BeginTransactionAsync();
        iniciada = true;
    }

    public async Task Confirmar()
    {
        if (transaccion is not null)
        {
            await transaccion.CommitAsync();
            await transaccion.DisposeAsync();
            transaccion = null;
        }
        iniciada = false;
    }

    public async Task Revertir()
    {
        if (transaccion is not null)
        {
            await transaccion.RollbackAsync();
            await transaccion.DisposeAsync();
            transaccion = null;
        }
        iniciada = false;
    }

    public async ValueTask DisposeAsync()
    {
        if (transaccion is not null)
        {
            await transaccion.DisposeAsync();
            transaccion = null;
        }

        if (conexion is not null)
        {
            await conexion.DisposeAsync();
            conexion = null;
        }
    }
}
