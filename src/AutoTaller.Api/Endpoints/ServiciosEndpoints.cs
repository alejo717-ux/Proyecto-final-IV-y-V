using AutoTaller.Api.Infraestructura;
using AutoTaller.Datos.Servicios;
using AutoTaller.Entidades.Servicios;
using AutoTaller.Negocio.Excepciones;

namespace AutoTaller.Api.Endpoints;

public static class ServiciosEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsServicios(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/servicios")
            .WithTags("Servicios")
            .AddEndpointFilter<FiltroBitacora>();

        // Listar -> 200
        grupo.MapGet("/", async (string? q, ServicioTallerBD bd) => Results.Ok(await bd.Listar(q)))
            .RequireAuthorization("servicios.ver")
            .Produces<IEnumerable<ServicioTaller>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        // Crear -> 201 (409 código repetido)
        grupo.MapPost("/", async (ServicioTaller nuevo, ServicioTallerBD bd) =>
        {
            Validar(nuevo);
            nuevo.Id = await bd.Insertar(nuevo);
            return Results.Created($"/api/servicios/{nuevo.Id}", nuevo);
        })
        .RequireAuthorization("servicios.crear")
        .Produces<ServicioTaller>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        // Editar -> 204 / 404
        grupo.MapPut("/{id:int}", async (int id, ServicioTaller datos, ServicioTallerBD bd) =>
        {
            Validar(datos);
            datos.Id = id;
            return await bd.Actualizar(datos) ? Results.NoContent() : Results.NotFound();
        })
        .RequireAuthorization("servicios.editar")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        // Baja lógica -> 204 / 404
        grupo.MapDelete("/{id:int}", async (int id, ServicioTallerBD bd) =>
            await bd.Desactivar(id) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization("servicios.eliminar")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static void Validar(ServicioTaller s)
    {
        var errores = new Dictionary<string, string[]>();

        Texto(errores, "codigo", "El código", s.Codigo, 20, obligatorio: true);
        Texto(errores, "nombre", "El nombre", s.Nombre, 100, obligatorio: true);
        Texto(errores, "descripcion", "La descripción", s.Descripcion, 250, obligatorio: false);

        if (s.Precio < 0 || s.Precio > 99999999.99m)
            errores["precio"] = ["El precio debe estar entre 0 y 99,999,999.99."];
        if (s.IntervaloKm is <= 0)
            errores["intervaloKm"] = ["El intervalo en km debe ser mayor que cero (o dejarlo vacío)."];
        if (s.IntervaloMeses is <= 0)
            errores["intervaloMeses"] = ["El intervalo en meses debe ser mayor que cero (o dejarlo vacío)."];

        if (errores.Count > 0)
            throw new ValidacionException("Los datos del servicio no son válidos.", errores);
    }

    private static void Texto(
        Dictionary<string, string[]> errores, string campo, string etiqueta,
        string? valor, int maximo, bool obligatorio)
    {
        if (string.IsNullOrWhiteSpace(valor))
        {
            if (obligatorio)
                errores[campo] = [$"{etiqueta} es obligatorio."];
            return;
        }

        if (valor.Trim().Length > maximo)
            errores[campo] = [$"{etiqueta} no puede superar {maximo} caracteres."];
    }
}
