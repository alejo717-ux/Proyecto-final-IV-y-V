using AutoTaller.Datos.Base;
using AutoTaller.Entidades.Clientes;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Clientes;

public sealed class ClienteBD : RepositorioBase<Cliente>
{
    private const string Columnas = @"
            id, tipo_documento, numero_documento, nombre, apellido, telefono, correo, direccion,
            activo, creado_en, actualizado_en";

    public ClienteBD(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
        : base(configuracion, "clientes", "id", nombreConexion)
    {
    }

    public override async Task<IEnumerable<Cliente>> Listar(string? q = null)
    {
        var lista = new List<Cliente>();
        await using var conexion = await AbrirConexion();

        string sql = $@"
            SELECT {Columnas}
            FROM clientes
            WHERE activo = 1
              AND (@q IS NULL OR nombre LIKE @patron OR apellido LIKE @patron OR numero_documento LIKE @patron)
            ORDER BY nombre, apellido;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@q", ANulo(q));
        cmd.Parameters.AddWithValue("@patron", $"%{q?.Trim()}%");

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(MapearCliente(reader));
        }

        return lista;
    }

    public override async Task<Cliente?> ObtenerPorId(int id)
    {
        await using var conexion = await AbrirConexion();

        string sql = $@"
            SELECT {Columnas}
            FROM clientes
            WHERE id = @id
            LIMIT 1;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapearCliente(reader) : null;
    }

    public override async Task<int> Insertar(Cliente entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            INSERT INTO clientes
                (tipo_documento, numero_documento, nombre, apellido, telefono, correo, direccion)
            VALUES
                (@tipoDocumento, @numeroDocumento, @nombre, @apellido, @telefono, @correo, @direccion);";

        await using var cmd = new MySqlCommand(sql, conexion);
        AgregarParametros(cmd, entidad);

        // Un (tipo, número) de documento repetido lanza MySqlException 1062 -> 409 en el ManejadorErrores
        await cmd.ExecuteNonQueryAsync();
        return (int)cmd.LastInsertedId;
    }

    public override async Task<bool> Actualizar(Cliente entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            UPDATE clientes
            SET tipo_documento   = @tipoDocumento,
                numero_documento = @numeroDocumento,
                nombre           = @nombre,
                apellido         = @apellido,
                telefono         = @telefono,
                correo           = @correo,
                direccion        = @direccion
            WHERE id = @id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        AgregarParametros(cmd, entidad);
        cmd.Parameters.AddWithValue("@id", entidad.Id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void AgregarParametros(MySqlCommand cmd, Cliente c)
    {
        cmd.Parameters.AddWithValue("@tipoDocumento", c.TipoDocumento.Trim().ToUpperInvariant());
        cmd.Parameters.AddWithValue("@numeroDocumento", c.NumeroDocumento.Trim());
        cmd.Parameters.AddWithValue("@nombre", c.Nombre.Trim());
        cmd.Parameters.AddWithValue("@apellido", ANulo(c.Apellido));
        cmd.Parameters.AddWithValue("@telefono", c.Telefono.Trim());
        cmd.Parameters.AddWithValue("@correo", ANulo(c.Correo));
        cmd.Parameters.AddWithValue("@direccion", ANulo(c.Direccion));
    }

    private static Cliente MapearCliente(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        TipoDocumento = reader.GetString("tipo_documento"),
        NumeroDocumento = reader.GetString("numero_documento"),
        Nombre = reader.GetString("nombre"),
        Apellido = EsColumnaNula(reader, "apellido") ? null : reader.GetString("apellido"),
        Telefono = reader.GetString("telefono"),
        Correo = EsColumnaNula(reader, "correo") ? null : reader.GetString("correo"),
        Direccion = EsColumnaNula(reader, "direccion") ? null : reader.GetString("direccion"),
        Activo = reader.GetBoolean("activo"),
        CreadoEn = reader.GetDateTime("creado_en"),
        // actualizado_en es NULL hasta el primer UPDATE
        ActualizadoEn = EsColumnaNula(reader, "actualizado_en")
            ? reader.GetDateTime("creado_en")
            : reader.GetDateTime("actualizado_en")
    };
}
