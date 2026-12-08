using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Base;

public abstract class ConexionBD
{
    private readonly string cadenaConexion;

    protected ConexionBD(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
    {
        cadenaConexion = configuracion.GetConnectionString(nombreConexion)
            ?? throw new InvalidOperationException($"Falta la cadena de conexión '{nombreConexion}'.");
    }

    protected async Task<MySqlConnection> AbrirConexion()
    {
        var conexion = new MySqlConnection(cadenaConexion);
        try
        {
            await conexion.OpenAsync();

            const string sqlModo = @"
                SET SESSION sql_mode = CONCAT_WS(',',
                    @@sql_mode,
                    'STRICT_ALL_TABLES',
                    'ERROR_FOR_DIVISION_BY_ZERO',
                    'NO_ZERO_DATE');";

            await using var cmdModo = new MySqlCommand(sqlModo, conexion);
            await cmdModo.ExecuteNonQueryAsync();

            return conexion;
        }
        catch
        {
            await conexion.DisposeAsync();
            throw;
        }
    }

    protected static object ANulo(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? DBNull.Value : valor.Trim();

    protected static object ANulo(int? valor) =>
        valor.HasValue ? valor.Value : DBNull.Value;

    protected static object ANulo(DateTime? valor) =>
        valor.HasValue ? valor.Value : DBNull.Value;

    protected static bool EsColumnaNula(IDataRecord reader, string columna) =>
        reader[columna] is DBNull;
}
