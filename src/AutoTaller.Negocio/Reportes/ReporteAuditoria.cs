using System.Globalization;
using AutoTaller.Datos.Seguridad;

namespace AutoTaller.Negocio.Reportes;

public sealed class ReporteAuditoria : ReporteBase
{
    private readonly BitacoraBD bitacoraBD;

    public ReporteAuditoria(BitacoraBD bitacoraBD)
    {
        this.bitacoraBD = bitacoraBD;
    }

    public override string Codigo => "auditoria";
    protected override string Titulo => "Reporte de Auditoría y Bitácora";
    protected override IReadOnlyList<string> Encabezados =>
    [
        "Id", "Fecha", "UsuarioId", "UsuarioLogin", "Accion",
        "Entidad", "EntidadId", "Ruta", "CodigoHttp", "Ip", "Detalle"
    ];

    protected override async Task<IReadOnlyList<IReadOnlyList<string>>> ObtenerFilas(DateTime? desde, DateTime? hasta)
    {
        var entradas = await bitacoraBD.Listar(top: 200, desde: desde, hasta: hasta);

        return entradas
            .Select(e => (IReadOnlyList<string>)
            [
                e.Id.ToString(CultureInfo.InvariantCulture),
                e.Fecha.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                e.UsuarioId?.ToString(CultureInfo.InvariantCulture) ?? "",
                e.UsuarioLogin ?? "",
                e.Accion,
                e.Entidad ?? "",
                e.EntidadId ?? "",
                e.Ruta ?? "",
                e.CodigoHttp?.ToString(CultureInfo.InvariantCulture) ?? "",
                e.Ip ?? "",
                e.Detalle ?? ""
            ])
            .ToList();
    }
}
