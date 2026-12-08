using AutoTaller.Api.Infraestructura;
using AutoTaller.Datos.Inventario;
using AutoTaller.Entidades.Inventario;
using AutoTaller.Negocio.Excepciones;

namespace AutoTaller.Api.Endpoints;

public static class RepuestosEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsRepuestos(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/repuestos")
            .WithTags("Repuestos")
            .AddEndpointFilter<FiltroBitacora>();

        // Listar -> 200   (?q=texto   ?bajos=true solo los de stock bajo)
        grupo.MapGet("/", async (string? q, bool? bajos, RepuestoBD bd) =>
            Results.Ok(await bd.Listar(q, bajos ?? false)))
            .RequireAuthorization("repuestos.ver")
            .Produces<IEnumerable<Repuesto>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        // Crear -> 201 (409 código repetido, 422 datos inválidos)
        grupo.MapPost("/", async (Repuesto nuevo, RepuestoBD bd) =>
        {
            Validar(nuevo);
            nuevo.Id = await bd.Insertar(nuevo);
            return Results.Created($"/api/repuestos/{nuevo.Id}", nuevo);
        })
        .RequireAuthorization("repuestos.crear")
        .Produces<Repuesto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        // Editar -> 204 / 404
        grupo.MapPut("/{id:int}", async (int id, Repuesto datos, RepuestoBD bd) =>
        {
            Validar(datos);
            datos.Id = id;
            return await bd.Actualizar(datos) ? Results.NoContent() : Results.NotFound();
        })
        .RequireAuthorization("repuestos.editar")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        // Baja lógica -> 204 / 404
        grupo.MapDelete("/{id:int}", async (int id, RepuestoBD bd) =>
            await bd.Desactivar(id) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization("repuestos.eliminar")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static void Validar(Repuesto r)
    {
        var errores = new Dictionary<string, string[]>();

        Texto(errores, "codigo", "El código", r.Codigo, 30, obligatorio: true);
        Texto(errores, "nombre", "El nombre", r.Nombre, 100, obligatorio: true);
        Texto(errores, "descripcion", "La descripción", r.Descripcion, 250, obligatorio: false);

        if (r.Costo < 0 || r.Costo > 99999999.99m)
            errores["costo"] = ["El costo debe estar entre 0 y 99,999,999.99."];
        if (r.MargenPct < 0 || r.MargenPct > 500)
            errores["margenPct"] = ["El margen debe estar entre 0 % y 500 %."];
        if (r.Stock < 0)
            errores["stock"] = ["El stock no puede ser negativo."];
        if (r.StockMinimo < 0)
            errores["stockMinimo"] = ["El stock mínimo no puede ser negativo."];

        if (errores.Count > 0)
            throw new ValidacionException("Los datos del repuesto no son válidos.", errores);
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
