using System.Globalization;
using System.Text;
using AutoTaller.Negocio.Contratos;

namespace AutoTaller.Negocio.Reportes;

public abstract class ReporteBase : IReporte
{
    public abstract string Codigo { get; }
    protected abstract string Titulo { get; }
    protected abstract IReadOnlyList<string> Encabezados { get; }

    protected abstract Task<IReadOnlyList<IReadOnlyList<string>>> ObtenerFilas(DateTime? desde, DateTime? hasta);

    public async Task<byte[]> GenerarCsv(DateTime? desde = null, DateTime? hasta = null)
    {
        var filas = await ObtenerFilas(desde, hasta);
        var sb = new StringBuilder();

        sb.AppendLine($"# {EscaparCelda(Titulo)}");
        sb.AppendLine($"# Generado: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}");

        if (desde.HasValue || hasta.HasValue)
        {
            string fDesde = desde.HasValue ? desde.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "inicio";
            string fHasta = hasta.HasValue ? hasta.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : "hoy";
            sb.AppendLine($"# Rango: {fDesde} a {fHasta}");
        }

        sb.AppendLine(string.Join(",", Encabezados.Select(EscaparCelda)));

        foreach (var fila in filas)
        {
            sb.AppendLine(string.Join(",", fila.Select(EscaparCelda)));
        }

        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
    }

    protected static string EscaparCelda(string? valor)
    {
        if (string.IsNullOrEmpty(valor))
            return "\"\"";

        return $"\"{valor.Replace("\"", "\"\"")}\"";
    }
}
