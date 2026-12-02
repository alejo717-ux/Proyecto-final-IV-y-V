using System.Text;
using AutoTaller.Datos.Base;
using AutoTaller.Entidades.Seguridad;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Seguridad;

public sealed class BitacoraBD : ConexionBD
{
    public BitacoraBD(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
        : base(configuracion, nombreConexion)
    {
    }

    public async Task Insertar(BitacoraEntrada entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada.Accion))
            throw new ArgumentException("La acción de bitácora es obligatoria.", nameof(entrada));

        await using var conexion = await AbrirConexion();

        const string sql = @"
            INSERT INTO bitacora
                (usuario_id, usuario_login, accion, entidad, entidad_id, ruta, codigo_http, ip, detalle)
            VALUES
                (@usuarioId, @usuarioLogin, @accion, @entidad, @entidadId, @ruta, @codigoHttp, @ip, @detalle);";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@usuarioId", ANulo(entrada.UsuarioId));
        cmd.Parameters.AddWithValue("@usuarioLogin", ANulo(entrada.UsuarioLogin));
        cmd.Parameters.AddWithValue("@accion", entrada.Accion.Trim().ToUpperInvariant());
        cmd.Parameters.AddWithValue("@entidad", ANulo(entrada.Entidad));
        cmd.Parameters.AddWithValue("@entidadId", ANulo(entrada.EntidadId));
        cmd.Parameters.AddWithValue("@ruta", ANulo(entrada.Ruta));
        cmd.Parameters.AddWithValue("@codigoHttp", entrada.CodigoHttp.HasValue ? entrada.CodigoHttp.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@ip", ANulo(entrada.Ip));
        cmd.Parameters.AddWithValue("@detalle", ANulo(entrada.Detalle));

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyList<BitacoraEntrada>> Listar(
        int top = 50,
        string? usuarioLogin = null,
        string? accion = null,
        string? entidad = null,
        DateTime? desde = null,
        DateTime? hasta = null)
    {
        int tope = top is < 1 or > 200 ? 50 : top;

        var filtros = new List<string>();
        var parametros = new List<MySqlParameter>();

        if (!string.IsNullOrWhiteSpace(usuarioLogin))
        {
            filtros.Add("usuario_login LIKE @usuarioLogin");
            parametros.Add(new MySqlParameter("@usuarioLogin", $"%{usuarioLogin.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(accion))
        {
            filtros.Add("accion = @accion");
            parametros.Add(new MySqlParameter("@accion", accion.Trim().ToUpperInvariant()));
        }

        if (!string.IsNullOrWhiteSpace(entidad))
        {
            filtros.Add("entidad = @entidad");
            parametros.Add(new MySqlParameter("@entidad", entidad.Trim()));
        }

        if (desde.HasValue)
        {
            filtros.Add("fecha >= @desde");
            parametros.Add(new MySqlParameter("@desde", desde.Value));
        }

        if (hasta.HasValue)
        {
            filtros.Add("fecha <= @hasta");
            parametros.Add(new MySqlParameter("@hasta", hasta.Value));
        }

        string where = filtros.Count > 0 ? $"WHERE {string.Join(" AND ", filtros)}" : string.Empty;

        var sqlDatos = new StringBuilder($@"
            SELECT id, usuario_id, usuario_login, fecha, accion, entidad, entidad_id, ruta, codigo_http, ip, detalle
            FROM bitacora
            {where}
            ORDER BY fecha DESC, id DESC
            LIMIT @tope;");

        await using var conexion = await AbrirConexion();
        await using var cmdDatos = new MySqlCommand(sqlDatos.ToString(), conexion);
        foreach (var p in parametros)
        {
            cmdDatos.Parameters.Add(new MySqlParameter(p.ParameterName, p.Value));
        }
        cmdDatos.Parameters.AddWithValue("@tope", tope);

        var items = new List<BitacoraEntrada>();
        await using var reader = await cmdDatos.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(MapearBitacora(reader));
        }

        return items;
    }

    private static BitacoraEntrada MapearBitacora(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt64("id"),
        UsuarioId = EsColumnaNula(reader, "usuario_id") ? null : reader.GetInt32("usuario_id"),
        UsuarioLogin = EsColumnaNula(reader, "usuario_login") ? null : reader.GetString("usuario_login"),
        Fecha = reader.GetDateTime("fecha"),
        Accion = reader.GetString("accion"),
        Entidad = EsColumnaNula(reader, "entidad") ? null : reader.GetString("entidad"),
        EntidadId = EsColumnaNula(reader, "entidad_id") ? null : reader.GetString("entidad_id"),
        Ruta = EsColumnaNula(reader, "ruta") ? null : reader.GetString("ruta"),
        CodigoHttp = EsColumnaNula(reader, "codigo_http") ? null : reader.GetInt16("codigo_http"),
        Ip = EsColumnaNula(reader, "ip") ? null : reader.GetString("ip"),
        Detalle = EsColumnaNula(reader, "detalle") ? null : reader.GetString("detalle")
    };
}
