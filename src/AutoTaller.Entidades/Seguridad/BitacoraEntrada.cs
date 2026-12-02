namespace AutoTaller.Entidades.Seguridad;

public class BitacoraEntrada
{
    public long Id { get; set; }
    public int? UsuarioId { get; set; }
    public string? UsuarioLogin { get; set; }
    public DateTime Fecha { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string? Entidad { get; set; }
    public string? EntidadId { get; set; }
    public string? Ruta { get; set; }
    public short? CodigoHttp { get; set; }
    public string? Ip { get; set; }
    public string? Detalle { get; set; }
}
