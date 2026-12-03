using AutoTaller.Datos.Base;
using AutoTaller.Entidades.Servicios;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Servicios;

public sealed class ServicioTallerBD : RepositorioBase<ServicioTaller>
{
    private const string Columnas = @"
            id, codigo, nombre, descripcion, precio, intervalo_km, intervalo_meses,
            activo, creado_en, actualizado_en";

    public ServicioTallerBD(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
        : base(configuracion, "servicios", "id", nombreConexion)
    {
    }

    public override async Task<IEnumerable<ServicioTaller>> Listar(string? q = null)
    {
        var lista = new List<ServicioTaller>();
        await using var conexion = await AbrirConexion();

        string sql = $@"
            SELECT {Columnas}
            FROM servicios
            WHERE activo = 1
              AND (@q IS NULL OR codigo LIKE @patron OR nombre LIKE @patron)
            ORDER BY nombre;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@q", ANulo(q));
        cmd.Parameters.AddWithValue("@patron", $"%{q?.Trim()}%");

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(MapearServicio(reader));
        }

        return lista;
    }

    // Lo usa E4 (OrdenServicio) para congelar el precio de la línea
    public override async Task<ServicioTaller?> ObtenerPorId(int id)
    {
        await using var conexion = await AbrirConexion();

        string sql = $@"
            SELECT {Columnas}
            FROM servicios
            WHERE id = @id
            LIMIT 1;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapearServicio(reader) : null;
    }

    public override async Task<int> Insertar(ServicioTaller entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            INSERT INTO servicios (codigo, nombre, descripcion, precio, intervalo_km, intervalo_meses)
            VALUES (@codigo, @nombre, @descripcion, @precio, @intervaloKm, @intervaloMeses);";

        await using var cmd = new MySqlCommand(sql, conexion);
        AgregarParametros(cmd, entidad);

        // Un código repetido lanza MySqlException 1062 -> 409 en el ManejadorErrores
        await cmd.ExecuteNonQueryAsync();
        return (int)cmd.LastInsertedId;
    }

    public override async Task<bool> Actualizar(ServicioTaller entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            UPDATE servicios
            SET codigo          = @codigo,
                nombre          = @nombre,
                descripcion     = @descripcion,
                precio          = @precio,
                intervalo_km    = @intervaloKm,
                intervalo_meses = @intervaloMeses
            WHERE id = @id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        AgregarParametros(cmd, entidad);
        cmd.Parameters.AddWithValue("@id", entidad.Id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void AgregarParametros(MySqlCommand cmd, ServicioTaller s)
    {
        cmd.Parameters.AddWithValue("@codigo", s.Codigo.Trim());
        cmd.Parameters.AddWithValue("@nombre", s.Nombre.Trim());
        cmd.Parameters.AddWithValue("@descripcion", ANulo(s.Descripcion));
        cmd.Parameters.AddWithValue("@precio", s.Precio);
        cmd.Parameters.AddWithValue("@intervaloKm", ANulo(s.IntervaloKm));
        cmd.Parameters.AddWithValue("@intervaloMeses", ANulo(s.IntervaloMeses));
    }

    private static ServicioTaller MapearServicio(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Codigo = reader.GetString("codigo"),
        Nombre = reader.GetString("nombre"),
        Descripcion = EsColumnaNula(reader, "descripcion") ? null : reader.GetString("descripcion"),
        Precio = reader.GetDecimal("precio"),
        IntervaloKm = EsColumnaNula(reader, "intervalo_km") ? null : reader.GetInt32("intervalo_km"),
        IntervaloMeses = EsColumnaNula(reader, "intervalo_meses") ? null : reader.GetInt32("intervalo_meses"),
        Activo = reader.GetBoolean("activo"),
        CreadoEn = reader.GetDateTime("creado_en"),
        // actualizado_en es NULL hasta el primer UPDATE
        ActualizadoEn = EsColumnaNula(reader, "actualizado_en")
            ? reader.GetDateTime("creado_en")
            : reader.GetDateTime("actualizado_en")
    };
}
