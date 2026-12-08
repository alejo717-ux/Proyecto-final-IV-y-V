namespace AutoTaller.Negocio.Contratos;

public interface IReporte
{
    string Codigo { get; }
    Task<byte[]> GenerarCsv(DateTime? desde = null, DateTime? hasta = null);
}
