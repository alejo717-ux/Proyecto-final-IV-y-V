using System.Security.Claims;
using AutoTaller.Entidades.Seguridad;
using AutoTaller.Negocio.Contratos;

namespace AutoTaller.Api.Infraestructura;

public sealed class FiltroBitacora : IEndpointFilter
{
    private readonly IBitacoraServicio bitacoraServicio;

    public FiltroBitacora(IBitacoraServicio bitacoraServicio)
    {
        this.bitacoraServicio = bitacoraServicio;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext contexto, EndpointFilterDelegate siguiente)
    {
        object? resultado = await siguiente(contexto);

        HttpContext http = contexto.HttpContext;
        string metodo = http.Request.Method.ToUpperInvariant();

        if (metodo is not ("POST" or "PUT" or "PATCH" or "DELETE"))
            return resultado;

        int statusCode = resultado is IStatusCodeHttpResult resConCodigo && resConCodigo.StatusCode.HasValue
            ? resConCodigo.StatusCode.Value
            : http.Response.StatusCode;

        string accion = metodo switch
        {
            "POST" => "CREAR",
            "PUT" => "ACTUALIZAR",
            "PATCH" => "CAMBIO_ESTADO",
            "DELETE" => "ELIMINAR",
            _ => "ACTUALIZAR"
        };

        int? usuarioId = int.TryParse(http.User.FindFirstValue(ClaimTypes.NameIdentifier), out int id) ? id : null;
        string? usuarioLogin = http.User.FindFirstValue(ClaimTypes.Name);
        string? ip = http.Connection.RemoteIpAddress?.ToString();
        string ruta = http.Request.Path.Value ?? string.Empty;

        string? entidad = ExtraerEntidad(ruta);
        string? entidadId = ExtraerEntidadId(ruta);

        try
        {
            await bitacoraServicio.Registrar(new BitacoraEntrada
            {
                UsuarioId = usuarioId,
                UsuarioLogin = usuarioLogin,
                Accion = accion,
                Entidad = entidad,
                EntidadId = entidadId,
                Ruta = ruta,
                CodigoHttp = (short)statusCode,
                Ip = ip,
                Detalle = $"{metodo} {ruta}"
            });
        }
        catch
        {
            // No interrumpe la respuesta principal si la auditoría falla puntualmente
        }

        return resultado;
    }

    private static string? ExtraerEntidad(string ruta)
    {
        string[] segmentos = ruta.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return segmentos.Length >= 2 ? segmentos[1] : null;
    }

    private static string? ExtraerEntidadId(string ruta)
    {
        string[] segmentos = ruta.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return segmentos.Length >= 3 ? segmentos[2] : null;
    }
}
