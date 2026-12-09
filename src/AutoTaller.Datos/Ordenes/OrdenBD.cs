using AutoTaller.Datos.Base;
using AutoTaller.Datos.Clientes;
using AutoTaller.Datos.Inventario;
using AutoTaller.Entidades.Ordenes;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Ordenes;

/// <summary>
/// Órdenes con sus líneas. Todo lo que toca más de una tabla va en una transacción.
/// Hereda ConexionBD (no RepositorioBase) porque Insertar/Actualizar manejan
/// encabezado + líneas y la entrega usa la conexión de E2 y E3.
/// Datos no conoce las excepciones de Negocio: devuelve bool o un motivo (string).
/// </summary>
public class OrdenBD : ConexionBD
{
    private readonly RepuestoBD _repuestoBD;
    private readonly VehiculoBD _vehiculoBD;

    public OrdenBD(IConfiguration configuracion, RepuestoBD repuestoBD, VehiculoBD vehiculoBD)
        : base(configuracion)
    {
        _repuestoBD = repuestoBD;
        _vehiculoBD = vehiculoBD;
    }

    private const string SelectOrden = @"
        SELECT o.id, o.vehiculo_id, o.mecanico_id, o.estado, o.km_ingreso, o.problema,
               o.fecha_ingreso, o.fecha_entrega, o.activo, o.creado_en, o.actualizado_en,
               v.placa,
               CONCAT_WS(' ', v.marca, v.modelo) AS vehiculo_descripcion,
               CONCAT_WS(' ', c.nombre, c.apellido) AS cliente_nombre,
               u.nombre_completo AS mecanico_nombre,
               COALESCE((SELECT SUM(d.cantidad * d.precio_unitario)
                         FROM detalle_orden d WHERE d.orden_id = o.id), 0) AS subtotal
        FROM ordenes_trabajo o
        INNER JOIN vehiculos v ON v.id = o.vehiculo_id
        INNER JOIN clientes  c ON c.id = v.cliente_id
        LEFT  JOIN usuarios  u ON u.id = o.mecanico_id";

    // ---------------------------------------------------------------- consultas

    /// <summary>Lista con filtro por estado y búsqueda por placa o cliente (tope 200).
    /// Las canceladas (activo = 0) solo salen si se piden con estado=CANCELADA.</summary>
    public async Task<List<OrdenTrabajo>> Listar(EstadoOrden? estado, string? q)
    {
        var lista = new List<OrdenTrabajo>();
        await using var conexion = await AbrirConexion();
        const string filtro = @"
        WHERE (o.activo = 1 OR @estado = 'CANCELADA')
          AND (@estado IS NULL OR o.estado = @estado)
          AND (@q IS NULL OR v.placa LIKE @patron OR c.nombre LIKE @patron OR c.apellido LIKE @patron)
        ORDER BY o.fecha_ingreso DESC, o.id DESC
        LIMIT 200;";
        await using var cmd = new MySqlCommand(SelectOrden + filtro, conexion);
        var texto = string.IsNullOrWhiteSpace(q) ? null : q.Trim();
        cmd.Parameters.AddWithValue("@estado", (object?)estado?.ToString() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@q", (object?)texto ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@patron", $"%{texto}%");

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            lista.Add(MapearOrden(reader));
        return lista;
    }

    /// <summary>Para los reportes: por fecha de ingreso, o por fecha de entrega si soloEntregadas.</summary>
    public async Task<List<OrdenTrabajo>> ListarParaReporte(DateTime? desde, DateTime? hasta, bool soloEntregadas)
    {
        var lista = new List<OrdenTrabajo>();
        await using var conexion = await AbrirConexion();
        string columnaFecha = soloEntregadas ? "o.fecha_entrega" : "o.fecha_ingreso";  // texto fijo, no viene del usuario
        string filtro = $@"
        WHERE (@soloEntregadas = 0 OR o.estado = 'ENTREGADA')
          AND (@desde IS NULL OR {columnaFecha} >= @desde)
          AND (@hasta IS NULL OR {columnaFecha} <  @hasta)
        ORDER BY FIELD(o.estado, 'RECIBIDA','EN_REPARACION','LISTA','ENTREGADA','CANCELADA'), {columnaFecha};";
        await using var cmd = new MySqlCommand(SelectOrden + filtro, conexion);
        cmd.Parameters.AddWithValue("@soloEntregadas", soloEntregadas ? 1 : 0);
        cmd.Parameters.AddWithValue("@desde", (object?)desde?.Date ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@hasta", (object?)hasta?.Date.AddDays(1) ?? DBNull.Value); // hasta inclusive

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            lista.Add(MapearOrden(reader));
        return lista;
    }

    /// <summary>Una orden con sus líneas (también las canceladas). null si no existe.</summary>
    public async Task<OrdenTrabajo?> ObtenerPorId(int id)
    {
        await using var conexion = await AbrirConexion();
        OrdenTrabajo? orden = null;

        await using (var cmd = new MySqlCommand(SelectOrden + " WHERE o.id = @id;", conexion))
        {
            cmd.Parameters.AddWithValue("@id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
                orden = MapearOrden(reader);
        }
        if (orden is null) return null;

        const string sqlLineas = @"
            SELECT id, orden_id, servicio_id, repuesto_id, descripcion, cantidad, precio_unitario, creado_en
            FROM detalle_orden WHERE orden_id = @id ORDER BY id;";
        await using (var cmd = new MySqlCommand(sqlLineas, conexion))
        {
            cmd.Parameters.AddWithValue("@id", id);
            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
                orden.Lineas.Add(MapearLinea(reader));
        }
        orden.Subtotal = orden.Lineas.Sum(l => l.Importe);
        return orden;
    }

    // ---------------------------------------------------------------- escrituras

    /// <summary>Encabezado + líneas, todo o nada. Devuelve el id nuevo.</summary>
    public async Task<int> Insertar(OrdenTrabajo orden)
    {
        await using var conexion = await AbrirConexion();
        await using var tx = await conexion.BeginTransactionAsync();
        try
        {
            const string sql = @"
                INSERT INTO ordenes_trabajo (vehiculo_id, mecanico_id, estado, km_ingreso, problema, fecha_ingreso)
                VALUES (@vehiculo, @mecanico, @estado, @km, @problema, @fecha);";
            await using var cmd = new MySqlCommand(sql, conexion, tx);
            cmd.Parameters.AddWithValue("@vehiculo", orden.VehiculoId);
            cmd.Parameters.AddWithValue("@mecanico", (object?)orden.MecanicoId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@estado", orden.Estado.ToString());
            cmd.Parameters.AddWithValue("@km", orden.KmIngreso);
            cmd.Parameters.AddWithValue("@problema", orden.Problema);
            cmd.Parameters.AddWithValue("@fecha", orden.FechaIngreso);
            await cmd.ExecuteNonQueryAsync();
            int id = (int)cmd.LastInsertedId;

            await InsertarLineas(conexion, tx, id, orden.Lineas);
            await tx.CommitAsync();
            return id;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    /// <summary>Actualiza el encabezado y reemplaza todas las líneas.
    /// false si la orden ya no es editable (alguien la cerró mientras tanto).</summary>
    public async Task<bool> Actualizar(OrdenTrabajo orden)
    {
        await using var conexion = await AbrirConexion();
        await using var tx = await conexion.BeginTransactionAsync();
        try
        {
            const string sql = @"
                UPDATE ordenes_trabajo
                SET mecanico_id = @mecanico, km_ingreso = @km, problema = @problema
                WHERE id = @id AND activo = 1 AND estado IN ('RECIBIDA','EN_REPARACION','LISTA');";
            await using (var cmd = new MySqlCommand(sql, conexion, tx))
            {
                cmd.Parameters.AddWithValue("@mecanico", (object?)orden.MecanicoId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@km", orden.KmIngreso);
                cmd.Parameters.AddWithValue("@problema", orden.Problema);
                cmd.Parameters.AddWithValue("@id", orden.Id);
                if (await cmd.ExecuteNonQueryAsync() == 0)
                {
                    await tx.RollbackAsync();
                    return false;
                }
            }

            await using (var borrar = new MySqlCommand("DELETE FROM detalle_orden WHERE orden_id = @id;", conexion, tx))
            {
                borrar.Parameters.AddWithValue("@id", orden.Id);
                await borrar.ExecuteNonQueryAsync();
            }

            await InsertarLineas(conexion, tx, orden.Id, orden.Lineas);
            await tx.CommitAsync();
            return true;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    /// <summary>Cambio simple de estado. Solo aplica si la orden sigue en "desde"
    /// (evita que dos personas la muevan a la vez). false = ya no estaba ahí.</summary>
    public async Task<bool> CambiarEstado(int id, EstadoOrden desde, EstadoOrden hacia)
    {
        await using var conexion = await AbrirConexion();
        const string sql = @"
            UPDATE ordenes_trabajo SET estado = @hacia
            WHERE id = @id AND estado = @desde AND activo = 1;";
        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@hacia", hacia.ToString());
        cmd.Parameters.AddWithValue("@desde", desde.ToString());
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>
    /// LISTA → ENTREGADA en una sola transacción: estado + fecha de entrega,
    /// descuento del stock de cada repuesto (E3) y próximo mantenimiento del vehículo (E2).
    /// Devuelve null si todo salió bien, o el motivo del 409 (y no cambia nada).
    /// </summary>
    public async Task<string?> Entregar(int id, int vehiculoId, int kmIngreso, int meses, int km)
    {
        await using var conexion = await AbrirConexion();
        await using var tx = await conexion.BeginTransactionAsync();
        try
        {
            const string sqlEstado = @"
                UPDATE ordenes_trabajo SET estado = 'ENTREGADA', fecha_entrega = NOW()
                WHERE id = @id AND estado = 'LISTA' AND activo = 1;";
            await using (var cmd = new MySqlCommand(sqlEstado, conexion, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (await cmd.ExecuteNonQueryAsync() == 0)
                {
                    await tx.RollbackAsync();
                    return "La orden ya no está en estado LISTA. Recárgala.";
                }
            }

            // Repuestos de la orden leídos dentro de la transacción, sumados por repuesto
            var repuestos = new List<(int Id, string Nombre, int Cantidad)>();
            const string sqlRepuestos = @"
                SELECT repuesto_id, MIN(descripcion) AS nombre, SUM(cantidad) AS cantidad
                FROM detalle_orden
                WHERE orden_id = @id AND repuesto_id IS NOT NULL
                GROUP BY repuesto_id;";
            await using (var cmd = new MySqlCommand(sqlRepuestos, conexion, tx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                    repuestos.Add((reader.GetInt32("repuesto_id"), reader.GetString("nombre"), Convert.ToInt32(reader.GetValue(2))));
            }

            foreach (var (repuestoId, nombre, cantidad) in repuestos)
            {
                if (!await _repuestoBD.DescontarStock(conexion, tx, repuestoId, cantidad))
                {
                    await tx.RollbackAsync();
                    return $"No hay stock suficiente de «{nombre}» (se necesitan {cantidad}). La orden sigue en LISTA.";
                }
            }

            await _vehiculoBD.ProgramarMantenimiento(conexion, tx, vehiculoId, kmIngreso, meses, km);
            await tx.CommitAsync();
            return null;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    /// <summary>Baja lógica: estado CANCELADA y activo = 0. false si ya no estaba en "desde".</summary>
    public async Task<bool> Cancelar(int id, EstadoOrden desde)
    {
        await using var conexion = await AbrirConexion();
        const string sql = @"
            UPDATE ordenes_trabajo SET estado = 'CANCELADA', activo = 0
            WHERE id = @id AND estado = @desde AND activo = 1;";
        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@desde", desde.ToString());
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // ---------------------------------------------------------------- privados

    private static async Task InsertarLineas(MySqlConnection conexion, MySqlTransaction tx, int ordenId, IEnumerable<DetalleOrden> lineas)
    {
        const string sql = @"
            INSERT INTO detalle_orden (orden_id, servicio_id, repuesto_id, descripcion, cantidad, precio_unitario)
            VALUES (@orden, @servicio, @repuesto, @descripcion, @cantidad, @precio);";
        foreach (var linea in lineas)
        {
            await using var cmd = new MySqlCommand(sql, conexion, tx);
            cmd.Parameters.AddWithValue("@orden", ordenId);
            cmd.Parameters.AddWithValue("@servicio", (object?)linea.ServicioId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@repuesto", (object?)linea.RepuestoId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@descripcion", linea.Descripcion);
            cmd.Parameters.AddWithValue("@cantidad", linea.Cantidad);
            cmd.Parameters.AddWithValue("@precio", linea.PrecioUnitario);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    private static int? EnteroNulo(MySqlDataReader r, string columna)
    {
        int i = r.GetOrdinal(columna);
        return r.IsDBNull(i) ? null : r.GetInt32(i);
    }

    private static string? TextoNulo(MySqlDataReader r, string columna)
    {
        int i = r.GetOrdinal(columna);
        return r.IsDBNull(i) ? null : r.GetString(i);
    }

    private static OrdenTrabajo MapearOrden(MySqlDataReader r)
    {
        int iEntrega = r.GetOrdinal("fecha_entrega");
        return new OrdenTrabajo
        {
            Id = r.GetInt32("id"),
            VehiculoId = r.GetInt32("vehiculo_id"),
            MecanicoId = EnteroNulo(r, "mecanico_id"),
            Estado = Enum.Parse<EstadoOrden>(r.GetString("estado")),
            KmIngreso = r.GetInt32("km_ingreso"),
            Problema = r.GetString("problema"),
            FechaIngreso = r.GetDateTime("fecha_ingreso"),
            FechaEntrega = r.IsDBNull(iEntrega) ? null : r.GetDateTime(iEntrega),
            Activo = r.GetBoolean("activo"),
            CreadoEn = r.GetDateTime("creado_en"),
            ActualizadoEn = r.GetDateTime("actualizado_en"),
            Placa = TextoNulo(r, "placa"),
            VehiculoDescripcion = TextoNulo(r, "vehiculo_descripcion"),
            ClienteNombre = TextoNulo(r, "cliente_nombre"),
            MecanicoNombre = TextoNulo(r, "mecanico_nombre"),
            Subtotal = r.GetDecimal("subtotal")
        };
    }

    private static DetalleOrden MapearLinea(MySqlDataReader r) => new()
    {
        Id = r.GetInt32("id"),
        OrdenId = r.GetInt32("orden_id"),
        ServicioId = EnteroNulo(r, "servicio_id"),
        RepuestoId = EnteroNulo(r, "repuesto_id"),
        Descripcion = r.GetString("descripcion"),
        Cantidad = r.GetInt32("cantidad"),
        PrecioUnitario = r.GetDecimal("precio_unitario"),
        CreadoEn = r.GetDateTime("creado_en")
    };
}
