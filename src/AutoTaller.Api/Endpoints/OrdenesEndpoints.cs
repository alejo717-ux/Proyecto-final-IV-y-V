using System.Security.Claims;
using AutoTaller.Api.Infraestructura;
using AutoTaller.Entidades.Ordenes;
using AutoTaller.Negocio.Ordenes;

namespace AutoTaller.Api.Endpoints;

/// <summary>
/// Los 6 endpoints de órdenes. Cada uno valida, llama a OrdenServicio y devuelve.
/// Los 409 / 422 / 403 los lanza OrdenServicio y los convierte ManejadorErrores.
/// </summary>
public static class OrdenesEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsOrdenes(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/ordenes").WithTags("Órdenes");

        // Listar -> 200 (422 si el estado no existe)
        grupo.MapGet("/", async (string? estado, string? q, OrdenServicio servicio) =>
            Results.Ok(await servicio.Listar(estado, q)))
            .RequireAuthorization("ordenes.ver");

        // Detalle con líneas y totales -> 200 / 404
        grupo.MapGet("/{id:int}", async (int id, OrdenServicio servicio) =>
        {
            var orden = await servicio.ObtenerPorId(id);
            return orden is null ? Results.NotFound() : Results.Ok(orden);
        }).RequireAuthorization("ordenes.ver");

        // Crear con sus líneas -> 201 / 422
        grupo.MapPost("/", async (OrdenTrabajo nueva, OrdenServicio servicio) =>
        {
            var creada = await servicio.Crear(nueva);
            return Results.Created($"/api/ordenes/{creada.Id}", creada);
        }).RequireAuthorization("ordenes.crear").AddEndpointFilter<FiltroBitacora>();

        // Editar y reemplazar líneas -> 204 / 404 / 403 / 409 / 422
        grupo.MapPut("/{id:int}", async (int id, OrdenTrabajo datos, OrdenServicio servicio, ClaimsPrincipal usuario) =>
            await servicio.Actualizar(id, datos, IdUsuario(usuario), Rol(usuario))
                ? Results.NoContent()
                : Results.NotFound())
            .RequireAuthorization("ordenes.editar").AddEndpointFilter<FiltroBitacora>();

        // Cambiar estado -> 204 / 404 / 403 / 409 (salto inválido o sin stock)
        grupo.MapPatch("/{id:int}/estado", async (int id, CambiarEstadoDto cambio, OrdenServicio servicio, ClaimsPrincipal usuario) =>
            await servicio.CambiarEstado(id, cambio.Estado, IdUsuario(usuario), Rol(usuario))
                ? Results.NoContent()
                : Results.NotFound())
            .RequireAuthorization("ordenes.cambiar_estado").AddEndpointFilter<FiltroBitacora>();

        // Cancelar (baja lógica) -> 204 / 404 / 409
        grupo.MapDelete("/{id:int}", async (int id, OrdenServicio servicio) =>
            await servicio.Cancelar(id) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization("ordenes.cancelar").AddEndpointFilter<FiltroBitacora>();

        return app;
    }

    // Lee el id y el rol del token. Ajusta los nombres si GeneradorJwt usa otros claims.
    private static int? IdUsuario(ClaimsPrincipal usuario)
    {
        var valor = usuario.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? usuario.FindFirstValue("sub")
                    ?? usuario.FindFirstValue("id");
        return int.TryParse(valor, out var id) ? id : null;
    }

    private static string? Rol(ClaimsPrincipal usuario) =>
        usuario.FindFirstValue(ClaimTypes.Role) ?? usuario.FindFirstValue("rol");
}
