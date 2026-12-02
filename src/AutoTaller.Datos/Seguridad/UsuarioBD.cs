using AutoTaller.Datos.Base;
using AutoTaller.Entidades.Seguridad;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Seguridad;

public sealed class UsuarioBD : RepositorioBase<Usuario>
{
    public UsuarioBD(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
        : base(configuracion, "usuarios", "id", nombreConexion)
    {
    }

    public override async Task<IEnumerable<Usuario>> Listar(string? q = null)
    {
        var lista = new List<Usuario>();
        await using var conexion = await AbrirConexion();

        const string sql = @"
            SELECT u.id, u.rol_id, u.usuario_login, u.nombre_completo, u.correo,
                   u.clave_hash, u.ultimo_acceso, u.activo, u.creado_en, u.actualizado_en,
                   r.codigo AS rol_codigo, r.nombre AS rol_nombre
            FROM usuarios u
            INNER JOIN roles r ON r.id = u.rol_id
            WHERE (@q IS NULL OR u.usuario_login LIKE @patron OR u.nombre_completo LIKE @patron OR u.correo LIKE @patron)
            ORDER BY u.id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@q", ANulo(q));
        cmd.Parameters.AddWithValue("@patron", $"%{q?.Trim()}%");

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(MapearUsuario(reader));
        }

        return lista;
    }

    public override async Task<Usuario?> ObtenerPorId(int id)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            SELECT u.id, u.rol_id, u.usuario_login, u.nombre_completo, u.correo,
                   u.clave_hash, u.ultimo_acceso, u.activo, u.creado_en, u.actualizado_en,
                   r.codigo AS rol_codigo, r.nombre AS rol_nombre
            FROM usuarios u
            INNER JOIN roles r ON r.id = u.rol_id
            WHERE u.id = @id
            LIMIT 1;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapearUsuario(reader) : null;
    }

    public async Task<Usuario?> ObtenerPorLoginOCorreo(string usuarioOCorreo)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            SELECT u.id, u.rol_id, u.usuario_login, u.nombre_completo, u.correo,
                   u.clave_hash, u.ultimo_acceso, u.activo, u.creado_en, u.actualizado_en,
                   r.codigo AS rol_codigo, r.nombre AS rol_nombre
            FROM usuarios u
            INNER JOIN roles r ON r.id = u.rol_id
            WHERE u.usuario_login = @valor OR u.correo = @valor
            LIMIT 1;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@valor", usuarioOCorreo.Trim());

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapearUsuario(reader) : null;
    }

    public override Task<int> Insertar(Usuario entidad) =>
        throw new NotSupportedException("La creación de usuarios no forma parte del alcance LITE-2.");

    public override Task<bool> Actualizar(Usuario entidad) =>
        throw new NotSupportedException("La edición de usuarios no forma parte del alcance LITE-2.");

    public async Task ActualizarUltimoAcceso(int usuarioId)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            UPDATE usuarios
            SET ultimo_acceso = CURRENT_TIMESTAMP
            WHERE id = @id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", usuarioId);
        await cmd.ExecuteNonQueryAsync();
    }

    private static Usuario MapearUsuario(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        RolId = reader.GetInt32("rol_id"),
        UsuarioLogin = reader.GetString("usuario_login"),
        NombreCompleto = reader.GetString("nombre_completo"),
        Correo = reader.GetString("correo"),
        ClaveHash = reader.GetString("clave_hash"),
        UltimoAcceso = EsColumnaNula(reader, "ultimo_acceso") ? null : reader.GetDateTime("ultimo_acceso"),
        Activo = reader.GetBoolean("activo"),
        CreadoEn = reader.GetDateTime("creado_en"),
        ActualizadoEn = reader.GetDateTime("actualizado_en"),
        RolCodigo = EsColumnaNula(reader, "rol_codigo") ? null : reader.GetString("rol_codigo"),
        RolNombre = EsColumnaNula(reader, "rol_nombre") ? null : reader.GetString("rol_nombre")
    };
}
