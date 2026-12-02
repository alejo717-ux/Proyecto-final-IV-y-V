using AutoTaller.Api.Infraestructura;
using AutoTaller.Datos.Seguridad;
using AutoTaller.Entidades.Dtos;
using AutoTaller.Entidades.Seguridad;
using AutoTaller.Negocio.Contratos;
using AutoTaller.Negocio.Excepciones;

namespace AutoTaller.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsAuth(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/auth")
            .WithTags("Autenticación")
            .AddEndpointFilter<FiltroBitacora>();

        grupo.MapPost("/login", async (
            LoginRequestDto solicitud,
            IAuthServicio authServicio,
            BitacoraBD bitacoraBD,
            HttpContext http) =>
        {
            string? ip = http.Connection.RemoteIpAddress?.ToString();
            string usuarioIntentado = solicitud?.UsuarioLogin?.Trim() ?? string.Empty;

            try
            {
                LoginResponseDto respuesta = await authServicio.Login(solicitud!);

                await IntentarRegistrarLogin(
                    bitacoraBD,
                    new BitacoraEntrada
                    {
                        UsuarioId = respuesta.Usuario.Id,
                        UsuarioLogin = respuesta.Usuario.UsuarioLogin,
                        Accion = "LOGIN_OK",
                        Entidad = "usuarios",
                        EntidadId = respuesta.Usuario.Id.ToString(),
                        Ruta = "/api/auth/login",
                        CodigoHttp = StatusCodes.Status200OK,
                        Ip = ip,
                        Detalle = "Inicio de sesión exitoso."
                    });

                return Results.Ok(respuesta);
            }
            catch (NoAutorizadoException)
            {
                await IntentarRegistrarLogin(
                    bitacoraBD,
                    new BitacoraEntrada
                    {
                        UsuarioLogin = string.IsNullOrWhiteSpace(usuarioIntentado) ? null : usuarioIntentado,
                        Accion = "LOGIN_FALLIDO",
                        Entidad = "usuarios",
                        Ruta = "/api/auth/login",
                        CodigoHttp = StatusCodes.Status401Unauthorized,
                        Ip = ip,
                        Detalle = "Intento de inicio de sesión rechazado."
                    });

                throw;
            }
        })
        .AllowAnonymous()
        .Produces<LoginResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        return app;
    }

    private static async Task IntentarRegistrarLogin(BitacoraBD bitacoraBD, BitacoraEntrada entrada)
    {
        try
        {
            await bitacoraBD.Insertar(entrada);
        }
        catch
        {
            // No interrumpe el login si falla la escritura en bitácora
        }
    }
}
