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

    public override async Task<IEnumerable<Usuario>> Listar()
    {
        var lista = new List<Usuario>();
        await using var conexion = await AbrirConexion();

        const string sql = @"
            SELECT u.id, u.rol_id, u.usuario_login, u.nombre_completo, u.correo,
                   u.clave_hash, u.ultimo_acceso, u.activo, u.creado_en, u.actualizado_en, u.version,
                   r.codigo AS rol_codigo, r.nombre AS rol_nombre
            FROM usuarios u
            INNER JOIN roles r ON r.id = u.rol_id
            ORDER BY u.id;";

        await using var cmd = new MySqlCommand(sql, conexion);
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
                   u.clave_hash, u.ultimo_acceso, u.activo, u.creado_en, u.actualizado_en, u.version,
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
                   u.clave_hash, u.ultimo_acceso, u.activo, u.creado_en, u.actualizado_en, u.version,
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

    public override async Task<int> Insertar(Usuario entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            INSERT INTO usuarios (rol_id, usuario_login, nombre_completo, correo, clave_hash, activo)
            VALUES (@rolId, @login, @nombre, @correo, @claveHash, @activo);
            SELECT LAST_INSERT_ID();";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@rolId", entidad.RolId);
        cmd.Parameters.AddWithValue("@login", entidad.UsuarioLogin.Trim());
        cmd.Parameters.AddWithValue("@nombre", entidad.NombreCompleto.Trim());
        cmd.Parameters.AddWithValue("@correo", entidad.Correo.Trim().ToLowerInvariant());
        cmd.Parameters.AddWithValue("@claveHash", entidad.ClaveHash);
        cmd.Parameters.AddWithValue("@activo", entidad.Activo ? 1 : 0);

        object? escalar = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(escalar);
    }

    public override async Task<bool> Actualizar(Usuario entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            UPDATE usuarios
            SET rol_id = @rolId,
                nombre_completo = @nombre,
                correo = @correo,
                activo = @activo,
                version = version + 1
            WHERE id = @id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", entidad.Id);
        cmd.Parameters.AddWithValue("@rolId", entidad.RolId);
        cmd.Parameters.AddWithValue("@nombre", entidad.NombreCompleto.Trim());
        cmd.Parameters.AddWithValue("@correo", entidad.Correo.Trim().ToLowerInvariant());
        cmd.Parameters.AddWithValue("@activo", entidad.Activo ? 1 : 0);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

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
        Activo = reader.GetInt32("activo") == 1,
        CreadoEn = reader.GetDateTime("creado_en"),
        ActualizadoEn = reader.GetDateTime("actualizado_en"),
        Version = reader.GetInt32("version"),
        RolCodigo = EsColumnaNula(reader, "rol_codigo") ? null : reader.GetString("rol_codigo"),
        RolNombre = EsColumnaNula(reader, "rol_nombre") ? null : reader.GetString("rol_nombre")
    };
}
