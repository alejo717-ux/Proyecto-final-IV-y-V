using AutoTaller.Datos.Base;
using AutoTaller.Entidades.Alertas;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Alertas;

// No hereda RepositorioBase: la tabla alertas no tiene activo ni baja lógica.
public sealed class AlertaBD : ConexionBD
{
    private const int ErrorDuplicado = 1062;

    public AlertaBD(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
        : base(configuracion, nombreConexion)
    {
    }

    // Horas que se respeta una alerta ya leída antes de volver a avisar
    // del mismo problema si sigue sin resolverse (p. ej. el stock sigue bajo).
    private const int HorasSilencioTrasLeida = 24;

    /// <summary>
    /// Guarda la alerta si no hay otra pendiente (sin leer) con la misma clave,
    /// ni una ya leída en las últimas 24 h (si no, al marcarla como leída el motor
    /// la volvería a crear en la siguiente consulta porque el problema sigue ahí).
    /// La columna generada clave_pendiente es UNIQUE: si ya existe, MySQL lanza
    /// el error 1062 y aquí se ignora. Devuelve true si la alerta era nueva.
    /// </summary>
    public async Task<bool> InsertarSiNoExiste(Alerta alerta)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            INSERT INTO alertas (tipo, mensaje, clave_unica)
            SELECT @tipo, @mensaje, @clave
            FROM DUAL
            WHERE NOT EXISTS (
                SELECT 1
                FROM alertas
                WHERE clave_unica = @clave
                  AND (leida = 0 OR creado_en >= DATE_SUB(NOW(), INTERVAL @horas HOUR))
            );";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@tipo", alerta.Tipo);
        cmd.Parameters.AddWithValue("@mensaje", alerta.Mensaje);
        cmd.Parameters.AddWithValue("@clave", alerta.Clave);
        cmd.Parameters.AddWithValue("@horas", HorasSilencioTrasLeida);

        try
        {
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
        catch (MySqlException ex) when (ex.Number == ErrorDuplicado)
        {
            return false;
        }
    }

    public async Task<IReadOnlyList<Alerta>> ListarNoLeidas(int top = 100)
    {
        int tope = top is < 1 or > 200 ? 100 : top;
        var lista = new List<Alerta>();
        await using var conexion = await AbrirConexion();

        const string sql = @"
            SELECT id, tipo, mensaje, clave_unica, leida, creado_en
            FROM alertas
            WHERE leida = 0
            ORDER BY creado_en DESC, id DESC
            LIMIT @tope;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@tope", tope);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new Alerta
            {
                Id = reader.GetInt32("id"),
                Tipo = reader.GetString("tipo"),
                Mensaje = reader.GetString("mensaje"),
                Clave = reader.GetString("clave_unica"),
                Leida = reader.GetBoolean("leida"),
                CreadoEn = reader.GetDateTime("creado_en")
            });
        }

        return lista;
    }

    // false = no existe ninguna alerta con ese id (404)
    public async Task<bool> MarcarLeida(int id)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            UPDATE alertas
            SET leida = 1
            WHERE id = @id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
