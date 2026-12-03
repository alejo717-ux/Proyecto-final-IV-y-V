using AutoTaller.Datos.Base;
using AutoTaller.Entidades.Clientes;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Clientes;

public sealed class VehiculoBD : RepositorioBase<Vehiculo>
{
    private const string ColumnasSelect = @"
            v.id, v.cliente_id, v.placa, v.marca, v.modelo, v.anio, v.color, v.km_actual,
            v.proximo_mant_fecha, v.proximo_mant_km, v.activo, v.creado_en, v.actualizado_en,
            TRIM(CONCAT_WS(' ', c.nombre, c.apellido)) AS cliente_nombre";

    // Vehículos cuyo mantenimiento vence en @avisoDias días o @avisoKm km (o ya venció)
    private const string CondicionProximo = @"(
                    (v.proximo_mant_fecha IS NOT NULL
                        AND v.proximo_mant_fecha <= DATE_ADD(CURDATE(), INTERVAL @avisoDias DAY))
                 OR (v.proximo_mant_km IS NOT NULL
                        AND v.proximo_mant_km - v.km_actual <= @avisoKm)
              )";

    private readonly int avisoDias;
    private readonly int avisoKm;

    public VehiculoBD(IConfiguration configuracion, string nombreConexion = "DefaultConnection")
        : base(configuracion, "vehiculos", "id", nombreConexion)
    {
        avisoDias = int.TryParse(configuracion["Mantenimiento:AvisoDias"], out int d) && d >= 0 ? d : 15;
        avisoKm = int.TryParse(configuracion["Mantenimiento:AvisoKm"], out int k) && k >= 0 ? k : 500;
    }

    public override Task<IEnumerable<Vehiculo>> Listar(string? q = null) =>
        Listar(q, null, false);

    public async Task<IEnumerable<Vehiculo>> Listar(string? q, int? clienteId, bool proximos)
    {
        var lista = new List<Vehiculo>();
        await using var conexion = await AbrirConexion();

        string sql = $@"
            SELECT {ColumnasSelect}
            FROM vehiculos v
            INNER JOIN clientes c ON c.id = v.cliente_id
            WHERE v.activo = 1
              AND (@clienteId IS NULL OR v.cliente_id = @clienteId)
              AND (@q IS NULL OR v.placa LIKE @patron OR v.marca LIKE @patron OR v.modelo LIKE @patron)
              AND (@proximos = 0 OR {CondicionProximo})
            ORDER BY v.placa;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@clienteId", ANulo(clienteId));
        cmd.Parameters.AddWithValue("@q", ANulo(q));
        cmd.Parameters.AddWithValue("@patron", $"%{q?.Trim()}%");
        cmd.Parameters.AddWithValue("@proximos", proximos ? 1 : 0);
        cmd.Parameters.AddWithValue("@avisoDias", avisoDias);
        cmd.Parameters.AddWithValue("@avisoKm", avisoKm);

        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(MapearVehiculo(reader));
        }

        return lista;
    }

    // Lo usa ReglaMantenimientoProximo
    public async Task<IEnumerable<Vehiculo>> ListarProximos() =>
        await Listar(null, null, true);

    public override async Task<Vehiculo?> ObtenerPorId(int id)
    {
        await using var conexion = await AbrirConexion();

        string sql = $@"
            SELECT {ColumnasSelect}
            FROM vehiculos v
            INNER JOIN clientes c ON c.id = v.cliente_id
            WHERE v.id = @id
            LIMIT 1;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", id);

        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? MapearVehiculo(reader) : null;
    }

    public override async Task<int> Insertar(Vehiculo entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            INSERT INTO vehiculos
                (cliente_id, placa, marca, modelo, anio, color, km_actual, proximo_mant_fecha, proximo_mant_km)
            VALUES
                (@clienteId, @placa, @marca, @modelo, @anio, @color, @kmActual, @proxFecha, @proxKm);";

        await using var cmd = new MySqlCommand(sql, conexion);
        AgregarParametros(cmd, entidad);

        // Placa repetida -> 1062 (409); cliente inexistente -> 1452 (422)
        await cmd.ExecuteNonQueryAsync();
        return (int)cmd.LastInsertedId;
    }

    public override async Task<bool> Actualizar(Vehiculo entidad)
    {
        await using var conexion = await AbrirConexion();

        const string sql = @"
            UPDATE vehiculos
            SET cliente_id         = @clienteId,
                placa              = @placa,
                marca              = @marca,
                modelo             = @modelo,
                anio               = @anio,
                color              = @color,
                km_actual          = @kmActual,
                proximo_mant_fecha = @proxFecha,
                proximo_mant_km    = @proxKm
            WHERE id = @id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        AgregarParametros(cmd, entidad);
        cmd.Parameters.AddWithValue("@id", entidad.Id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    /// <summary>
    /// Contrato con E4: se llama dentro de la transacción de OrdenBD al entregar una orden.
    /// Guarda el próximo mantenimiento (hoy + meses, kmIngreso + km) y sube km_actual si hace falta.
    /// </summary>
    public async Task<bool> ProgramarMantenimiento(
        MySqlConnection conexion,
        MySqlTransaction transaccion,
        int vehiculoId,
        int kmIngreso,
        int meses,
        int km)
    {
        const string sql = @"
            UPDATE vehiculos
            SET proximo_mant_fecha = DATE_ADD(CURDATE(), INTERVAL @meses MONTH),
                proximo_mant_km    = @kmIngreso + @km,
                km_actual          = GREATEST(km_actual, @kmIngreso)
            WHERE id = @id;";

        await using var cmd = new MySqlCommand(sql, conexion, transaccion);
        cmd.Parameters.AddWithValue("@meses", meses);
        cmd.Parameters.AddWithValue("@kmIngreso", kmIngreso);
        cmd.Parameters.AddWithValue("@km", km);
        cmd.Parameters.AddWithValue("@id", vehiculoId);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    private static void AgregarParametros(MySqlCommand cmd, Vehiculo v)
    {
        cmd.Parameters.AddWithValue("@clienteId", v.ClienteId);
        cmd.Parameters.AddWithValue("@placa", v.Placa.Trim().ToUpperInvariant());
        cmd.Parameters.AddWithValue("@marca", v.Marca.Trim());
        cmd.Parameters.AddWithValue("@modelo", v.Modelo.Trim());
        cmd.Parameters.AddWithValue("@anio", v.Anio);
        cmd.Parameters.AddWithValue("@color", ANulo(v.Color));
        cmd.Parameters.AddWithValue("@kmActual", v.KmActual);
        cmd.Parameters.AddWithValue("@proxFecha", ANulo(v.ProxMantFecha?.Date));
        cmd.Parameters.AddWithValue("@proxKm", ANulo(v.ProxMantKm));
    }

    private static Vehiculo MapearVehiculo(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        ClienteId = reader.GetInt32("cliente_id"),
        Placa = reader.GetString("placa"),
        Marca = reader.GetString("marca"),
        Modelo = reader.GetString("modelo"),
        Anio = reader.GetInt32("anio"),
        Color = EsColumnaNula(reader, "color") ? null : reader.GetString("color"),
        KmActual = reader.GetInt32("km_actual"),
        ProxMantFecha = EsColumnaNula(reader, "proximo_mant_fecha") ? null : reader.GetDateTime("proximo_mant_fecha"),
        ProxMantKm = EsColumnaNula(reader, "proximo_mant_km") ? null : reader.GetInt32("proximo_mant_km"),
        Activo = reader.GetBoolean("activo"),
        CreadoEn = reader.GetDateTime("creado_en"),
        // actualizado_en es NULL hasta el primer UPDATE
        ActualizadoEn = EsColumnaNula(reader, "actualizado_en")
            ? reader.GetDateTime("creado_en")
            : reader.GetDateTime("actualizado_en"),
        ClienteNombre = EsColumnaNula(reader, "cliente_nombre") ? null : reader.GetString("cliente_nombre")
    };
}
