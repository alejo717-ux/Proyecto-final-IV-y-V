using System.Security.Claims;
using AutoTaller.Datos.Seguridad;
using AutoTaller.Entidades.Seguridad;
using AutoTaller.Negocio.Excepciones;

namespace AutoTaller.Api.Infraestructura;

public sealed class FiltroBitacora : IEndpointFilter
{
    private readonly BitacoraBD bitacoraBD;

    public FiltroBitacora(BitacoraBD bitacoraBD)
    {
        this.bitacoraBD = bitacoraBD;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext contexto, EndpointFilterDelegate siguiente)
    {
        HttpContext http = contexto.HttpContext;
        string metodo = http.Request.Method.ToUpperInvariant();

        if (metodo is not ("POST" or "PUT" or "PATCH" or "DELETE"))
            return await siguiente(contexto);

        object? resultado = null;
        int statusCode;

        try
        {
            resultado = await siguiente(contexto);
            statusCode = resultado is IStatusCodeHttpResult resConCodigo && resConCodigo.StatusCode.HasValue
                ? resConCodigo.StatusCode.Value
                : http.Response.StatusCode;
        }
        catch (ExcepcionNegocio exNeg)
        {
            statusCode = exNeg.CodigoHttp;
            await IntentarRegistrar(http, metodo, statusCode);
            throw;
        }
        catch
        {
            statusCode = StatusCodes.Status500InternalServerError;
            await IntentarRegistrar(http, metodo, statusCode);
            throw;
        }

        await IntentarRegistrar(http, metodo, statusCode);
        return resultado;
    }

    private async Task IntentarRegistrar(HttpContext http, string metodo, int statusCode)
    {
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
            await bitacoraBD.Insertar(new BitacoraEntrada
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
