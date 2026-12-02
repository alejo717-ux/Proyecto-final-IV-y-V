using AutoTaller.Entidades.Dtos.Comunes;
using AutoTaller.Entidades.Seguridad;

namespace AutoTaller.Negocio.Contratos;

public interface IBitacoraServicio
{
    Task Registrar(BitacoraEntrada entrada);
    Task<ResultadoPaginado<BitacoraEntrada>> Consultar(
        string? usuarioLogin,
        string? accion,
        string? entidad,
        DateTime? desde,
        DateTime? hasta,
        int page,
        int pageSize);
}
