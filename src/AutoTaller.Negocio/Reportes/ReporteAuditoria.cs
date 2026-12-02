using System.Globalization;
using System.Text;
using AutoTaller.Entidades.Seguridad;

namespace AutoTaller.Negocio.Reportes;

public static class ReporteAuditoria
{
    public static string GenerarResumenTexto(IEnumerable<BitacoraEntrada> entradas)
    {
        var lista = entradas.ToList();
        var sb = new StringBuilder();

        sb.AppendLine("=== REPORTE DE AUDITORÍA / BITÁCORA (AUTOTALLER) ===");
        sb.AppendLine($"Generado (UTC): {DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Total de registros: {lista.Count}");
        sb.AppendLine(new string('-', 60));

        foreach (var e in lista)
        {
            string fecha = e.Fecha.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            string usuario = string.IsNullOrWhiteSpace(e.UsuarioLogin) ? "(anónimo)" : e.UsuarioLogin;
            string entidad = string.IsNullOrWhiteSpace(e.Entidad) ? "-" : $"{e.Entidad}#{e.EntidadId ?? "?"}";
            string estadoHttp = e.CodigoHttp.HasValue ? e.CodigoHttp.Value.ToString() : "-";

            sb.AppendLine($"[{fecha}] {usuario} | {e.Accion} | {entidad} | HTTP {estadoHttp} | {e.Detalle ?? ""}");
        }

        return sb.ToString();
    }

    public static byte[] ExportarCsvUtf8(IEnumerable<BitacoraEntrada> entradas)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,FechaUtc,UsuarioId,UsuarioLogin,Accion,Entidad,EntidadId,Ruta,CodigoHttp,Ip,Detalle");

        foreach (var e in entradas)
        {
            sb.AppendJoin(",",
                e.Id,
                EscaparCsv(e.Fecha.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
                e.UsuarioId?.ToString() ?? "",
                EscaparCsv(e.UsuarioLogin),
                EscaparCsv(e.Accion),
                EscaparCsv(e.Entidad),
                EscaparCsv(e.EntidadId),
                EscaparCsv(e.Ruta),
                e.CodigoHttp?.ToString() ?? "",
                EscaparCsv(e.Ip),
                EscaparCsv(e.Detalle));
            sb.AppendLine();
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    private static string EscaparCsv(string? valor)
    {
        if (string.IsNullOrEmpty(valor))
            return "\"\"";

        return $"\"{valor.Replace("\"", "\"\"")}\"";
    }
}
