using AutoTaller.Entidades.Base;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace AutoTaller.Datos.Base;

public abstract class RepositorioBase<TEntidad> : ConexionBD, IRepositorio<TEntidad>
    where TEntidad : EntidadBase
{
    protected string NombreTabla { get; }
    protected string ColumnaId { get; }

    protected RepositorioBase(
        IConfiguration configuracion,
        string nombreTabla,
        string columnaId = "id",
        string nombreConexion = "DefaultConnection")
        : base(configuracion, nombreConexion)
    {
        NombreTabla = nombreTabla;
        ColumnaId = columnaId;
    }

    public abstract Task<IEnumerable<TEntidad>> Listar();
    public abstract Task<TEntidad?> ObtenerPorId(int id);
    public abstract Task<int> Insertar(TEntidad entidad);
    public abstract Task<bool> Actualizar(TEntidad entidad);

    public virtual async Task<bool> Eliminar(int id)
    {
        await using var conexion = await AbrirConexion();
        string sql = $"DELETE FROM `{NombreTabla}` WHERE `{ColumnaId}` = @id;";

        await using var cmd = new MySqlCommand(sql, conexion);
        cmd.Parameters.AddWithValue("@id", id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    protected static async Task<bool> EjecutarBajaLogica(
        MySqlConnection conexion,
        string nombreTabla,
        int id,
        bool activo,
        string columnaId = "id",
        MySqlTransaction? transaccion = null)
    {
        string sql = $@"
            UPDATE `{nombreTabla}`
            SET `activo` = @activo,
                `actualizado_en` = CURRENT_TIMESTAMP,
                `version` = `version` + 1
            WHERE `{columnaId}` = @id;";

        await using var cmd = new MySqlCommand(sql, conexion, transaccion);
        cmd.Parameters.AddWithValue("@activo", activo ? 1 : 0);
        cmd.Parameters.AddWithValue("@id", id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
