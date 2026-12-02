using AutoTaller.Datos.Base;
using AutoTaller.Entidades.Seguridad;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Seguridad;

public sealed class RolBD : RepositorioBase<Rol>
{
    public RolBD(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
        : base(configuracion, "roles", "id", nombreConexion)
    {
    }

    public override async Task<IEnumerable<Rol>> Listar()
    {
        var lista = new List<Rol>();
        await using var conexion = await AbrirConexion();

        const string sql = @"
            SELECT id, codigo, nombre, activo, creado_en, actualizado_en, version
            FROM roles
            ORDER BY id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(MapearRol(reader));
        }

        return lista;
    }

    public override async Task<Rol?> ObtenerPorId(int id)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            SELECT id, codigo, nombre, activo, creado_en, actualizado_en, version
            FROM roles
            WHERE id = @id
            LIMIT 1;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapearRol(reader) : null;
    }

    public override async Task<int> Insertar(Rol entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            INSERT INTO roles (codigo, nombre, activo)
            VALUES (@codigo, @nombre, @activo);
            SELECT LAST_INSERT_ID();";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@codigo", entidad.Codigo.Trim().ToUpperInvariant());
        cmd.Parameters.AddWithValue("@nombre", entidad.Nombre.Trim());
        cmd.Parameters.AddWithValue("@activo", entidad.Activo ? 1 : 0);

        object? escalar = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(escalar);
    }

    public override async Task<bool> Actualizar(Rol entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            UPDATE roles
            SET codigo = @codigo,
                nombre = @nombre,
                activo = @activo,
                version = version + 1
            WHERE id = @id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", entidad.Id);
        cmd.Parameters.AddWithValue("@codigo", entidad.Codigo.Trim().ToUpperInvariant());
        cmd.Parameters.AddWithValue("@nombre", entidad.Nombre.Trim());
        cmd.Parameters.AddWithValue("@activo", entidad.Activo ? 1 : 0);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static Rol MapearRol(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Codigo = reader.GetString("codigo"),
        Nombre = reader.GetString("nombre"),
        Activo = reader.GetInt32("activo") == 1,
        CreadoEn = reader.GetDateTime("creado_en"),
        ActualizadoEn = reader.GetDateTime("actualizado_en"),
        Version = reader.GetInt32("version")
    };
}
