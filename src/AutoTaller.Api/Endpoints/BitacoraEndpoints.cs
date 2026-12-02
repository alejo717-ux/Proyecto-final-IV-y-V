using AutoTaller.Datos.Seguridad;

namespace AutoTaller.Api.Endpoints;

public static class BitacoraEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsBitacora(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/bitacora")
            .WithTags("Bitácora")
            .RequireAuthorization("bitacora.ver");

        grupo.MapGet("/", async (
            BitacoraBD bitacoraBD,
            int top = 50,
            string? usuarioLogin = null,
            string? accion = null,
            string? entidad = null,
            DateTime? desde = null,
            DateTime? hasta = null) =>
        {
            var items = await bitacoraBD.Listar(top, usuarioLogin, accion, entidad, desde, hasta);
            return Results.Ok(items);
        })
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        return app;
    }
}
