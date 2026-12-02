using AutoTaller.Entidades.Dtos;
using AutoTaller.Entidades.Dtos.Comunes;
using AutoTaller.Negocio.Contratos;

namespace AutoTaller.Api.Endpoints;

public static class BitacoraEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsBitacora(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/bitacora")
            .WithTags("Bitácora")
            .RequireAuthorization("bitacora.ver");

        grupo.MapGet("/", async (
            string? usuarioLogin,
            string? accion,
            string? entidad,
            DateTime? desde,
            DateTime? hasta,
            int page = 1,
            int pageSize = 20,
            IBitacoraServicio bitacoraServicio = null!) =>
        {
            var resultado = await bitacoraServicio.Consultar(
                usuarioLogin, accion, entidad, desde, hasta, page, pageSize);

            var items = resultado.Items
                .Select(b => new BitacoraItemDto(
                    b.Id,
                    b.UsuarioId,
                    b.UsuarioLogin,
                    b.Fecha,
                    b.Accion,
                    b.Entidad,
                    b.EntidadId,
                    b.Ruta,
                    b.CodigoHttp,
                    b.Ip,
                    b.Detalle))
                .ToList();

            return Results.Ok(new ResultadoPaginado<BitacoraItemDto>(
                items, resultado.Total, resultado.Page, resultado.PageSize));
        })
        .Produces<ResultadoPaginado<BitacoraItemDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden);

        return app;
    }
}
