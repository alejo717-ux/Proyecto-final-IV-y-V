using AutoTaller.Datos.Base;
using AutoTaller.Entidades.Inventario;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Inventario;

public sealed class RepuestoBD : RepositorioBase<Repuesto>
{
    private const string Columnas = @"
            id, codigo, nombre, descripcion, costo, margen_pct, stock, stock_minimo,
            activo, creado_en, actualizado_en";

    public RepuestoBD(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
        : base(configuracion, "repuestos", "id", nombreConexion)
    {
    }

    public override Task<IEnumerable<Repuesto>> Listar(string? q = null) =>
        Listar(q, false);

    // ?bajos=true -> solo los que tienen stock <= stock_minimo
    public async Task<IEnumerable<Repuesto>> Listar(string? q, bool bajos)
    {
        var lista = new List<Repuesto>();
        await using var conexion = await AbrirConexion();

        string sql = $@"
            SELECT {Columnas}
            FROM repuestos
            WHERE activo = 1
              AND (@q IS NULL OR codigo LIKE @patron OR nombre LIKE @patron)
              AND (@bajos = 0 OR stock <= stock_minimo)
            ORDER BY nombre;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@q", ANulo(q));
        cmd.Parameters.AddWithValue("@patron", $"%{q?.Trim()}%");
        cmd.Parameters.AddWithValue("@bajos", bajos ? 1 : 0);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(MapearRepuesto(reader));
        }

        return lista;
    }

    // Lo usa ReglaStockBajo
    public Task<IEnumerable<Repuesto>> ListarBajos() => Listar(null, true);

    // Contrato con E4: OrdenServicio lo usa para congelar el precio de la línea
    public override async Task<Repuesto?> ObtenerPorId(int id)
    {
        await using var conexion = await AbrirConexion();

        string sql = $@"
            SELECT {Columnas}
            FROM repuestos
            WHERE id = @id
            LIMIT 1;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapearRepuesto(reader) : null;
    }

    public override async Task<int> Insertar(Repuesto entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            INSERT INTO repuestos (codigo, nombre, descripcion, costo, margen_pct, stock, stock_minimo)
            VALUES (@codigo, @nombre, @descripcion, @costo, @margenPct, @stock, @stockMinimo);";

        await using var cmd = new MySqlCommand(sql, conexion);
        AgregarParametros(cmd, entidad);

        // Un código repetido lanza MySqlException 1062 -> 409 en el ManejadorErrores
        await cmd.ExecuteNonQueryAsync();
        return (int)cmd.LastInsertedId;
    }

    public override async Task<bool> Actualizar(Repuesto entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            UPDATE repuestos
            SET codigo       = @codigo,
                nombre       = @nombre,
                descripcion  = @descripcion,
                costo        = @costo,
                margen_pct   = @margenPct,
                stock        = @stock,
                stock_minimo = @stockMinimo
            WHERE id = @id AND activo = 1;";

        await using var cmd = new MySqlCommand(sql, conexion);
        AgregarParametros(cmd, entidad);
        cmd.Parameters.AddWithValue("@id", entidad.Id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>
    /// Contrato con E4: se llama dentro de la transacción de OrdenBD al entregar una orden.
    /// Resta la cantidad en UNA sola instrucción y solo si alcanza el stock
    /// (así dos órdenes a la vez no pueden dejarlo negativo).
    /// Devuelve false si no había stock suficiente: E4 hace rollback y responde 409.
    /// </summary>
    public async Task<bool> DescontarStock(
        MySqlConnection conexion,
        MySqlTransaction transaccion,
        int repuestoId,
        int cantidad)
    {
        const string sql = @"
            UPDATE repuestos
            SET stock = stock - @cantidad
            WHERE id = @id AND activo = 1 AND stock >= @cantidad;";

        await using var cmd = new MySqlCommand(sql, conexion, transaccion);
        cmd.Parameters.AddWithValue("@cantidad", cantidad);
        cmd.Parameters.AddWithValue("@id", repuestoId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void AgregarParametros(MySqlCommand cmd, Repuesto r)
    {
        cmd.Parameters.AddWithValue("@codigo", r.Codigo.Trim().ToUpperInvariant());
        cmd.Parameters.AddWithValue("@nombre", r.Nombre.Trim());
        cmd.Parameters.AddWithValue("@descripcion", ANulo(r.Descripcion));
        cmd.Parameters.AddWithValue("@costo", r.Costo);
        cmd.Parameters.AddWithValue("@margenPct", r.MargenPct);
        cmd.Parameters.AddWithValue("@stock", r.Stock);
        cmd.Parameters.AddWithValue("@stockMinimo", r.StockMinimo);
    }

    private static Repuesto MapearRepuesto(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Codigo = reader.GetString("codigo"),
        Nombre = reader.GetString("nombre"),
        Descripcion = EsColumnaNula(reader, "descripcion") ? null : reader.GetString("descripcion"),
        Costo = reader.GetDecimal("costo"),
        MargenPct = reader.GetDecimal("margen_pct"),
        Stock = reader.GetInt32("stock"),
        StockMinimo = reader.GetInt32("stock_minimo"),
        Activo = reader.GetBoolean("activo"),
        CreadoEn = reader.GetDateTime("creado_en"),
        ActualizadoEn = EsColumnaNula(reader, "actualizado_en")
            ? reader.GetDateTime("creado_en")
            : reader.GetDateTime("actualizado_en")
    };
}
