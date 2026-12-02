using AutoTaller.Datos.Seguridad;
using AutoTaller.Entidades.Dtos.Comunes;
using AutoTaller.Entidades.Seguridad;
using AutoTaller.Negocio.Contratos;
using AutoTaller.Negocio.Excepciones;

namespace AutoTaller.Negocio.Seguridad;

public sealed class BitacoraServicio : IBitacoraServicio
{
    private readonly BitacoraBD bitacoraBD;

    public BitacoraServicio(BitacoraBD bitacoraBD)
    {
        this.bitacoraBD = bitacoraBD;
    }

    public async Task Registrar(BitacoraEntrada entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada.Accion))
            throw new ValidacionException("La acción de bitácora es obligatoria.");

        await bitacoraBD.Insertar(entrada);
    }

    public async Task<ResultadoPaginado<BitacoraEntrada>> Consultar(
        string? usuarioLogin,
        string? accion,
        string? entidad,
        DateTime? desde,
        DateTime? hasta,
        int page,
        int pageSize)
    {
        if (desde.HasValue && hasta.HasValue && desde.Value > hasta.Value)
            throw new ValidacionException("La fecha 'desde' no puede ser mayor que 'hasta'.");

        return await bitacoraBD.Consultar(usuarioLogin, accion, entidad, desde, hasta, page, pageSize);
    }
}
