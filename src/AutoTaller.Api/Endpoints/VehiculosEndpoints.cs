using AutoTaller.Api.Infraestructura;
using AutoTaller.Datos.Clientes;
using AutoTaller.Entidades.Clientes;
using AutoTaller.Negocio.Excepciones;

namespace AutoTaller.Api.Endpoints;

public static class VehiculosEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsVehiculos(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/vehiculos")
            .WithTags("Vehículos")
            .AddEndpointFilter<FiltroBitacora>();

        // Listar -> 200. ?q= busca por placa/marca/modelo; ?clienteId= filtra por dueño;
        // ?proximos=true devuelve solo los de mantenimiento próximo.
        grupo.MapGet("/", async (string? q, int? clienteId, bool? proximos, VehiculoBD bd) =>
            Results.Ok(await bd.Listar(q, clienteId, proximos ?? false)))
            .RequireAuthorization("vehiculos.ver")
            .Produces<IEnumerable<Vehiculo>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        // Crear -> 201 (409 placa repetida; 422 si el cliente no existe, vía error 1452)
        grupo.MapPost("/", async (Vehiculo nuevo, VehiculoBD bd) =>
        {
            Validar(nuevo);
            nuevo.Placa = nuevo.Placa.Trim().ToUpperInvariant();
            nuevo.Id = await bd.Insertar(nuevo);
            return Results.Created($"/api/vehiculos/{nuevo.Id}", nuevo);
        })
        .RequireAuthorization("vehiculos.crear")
        .Produces<Vehiculo>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        // Editar -> 204 / 404 / 422 (el kilometraje no puede bajar)
        grupo.MapPut("/{id:int}", async (int id, Vehiculo datos, VehiculoBD bd) =>
        {
            Validar(datos);

            Vehiculo? actual = await bd.ObtenerPorId(id);
            if (actual is null)
                return Results.NotFound();

            if (datos.KmActual < actual.KmActual)
            {
                throw new ValidacionException(
                    "El kilometraje no puede disminuir.",
                    new Dictionary<string, string[]>
                    {
                        ["kmActual"] = [$"El kilometraje registrado es {actual.KmActual} km; el nuevo valor ({datos.KmActual} km) es menor."]
                    });
            }

            datos.Id = id;
            datos.Placa = datos.Placa.Trim().ToUpperInvariant();
            return await bd.Actualizar(datos) ? Results.NoContent() : Results.NotFound();
        })
        .RequireAuthorization("vehiculos.editar")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        // Baja lógica -> 204 / 404
        grupo.MapDelete("/{id:int}", async (int id, VehiculoBD bd) =>
            await bd.Desactivar(id) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization("vehiculos.eliminar")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static void Validar(Vehiculo v)
    {
        var errores = new Dictionary<string, string[]>();
        int anioMaximo = DateTime.Today.Year + 1;

        if (v.ClienteId <= 0)
            errores["clienteId"] = ["Debe indicar el cliente dueño del vehículo."];

        Texto(errores, "placa", "La placa", v.Placa, 10, obligatorio: true);
        Texto(errores, "marca", "La marca", v.Marca, 40, obligatorio: true);
        Texto(errores, "modelo", "El modelo", v.Modelo, 40, obligatorio: true);
        Texto(errores, "color", "El color", v.Color, 30, obligatorio: false);

        if (v.Anio < 1950 || v.Anio > anioMaximo)
            errores["anio"] = [$"El año debe estar entre 1950 y {anioMaximo}."];
        if (v.KmActual < 0)
            errores["kmActual"] = ["El kilometraje no puede ser negativo."];
        if (v.ProxMantKm is <= 0)
            errores["proxMantKm"] = ["El kilometraje del próximo mantenimiento debe ser mayor que cero."];

        if (errores.Count > 0)
            throw new ValidacionException("Los datos del vehículo no son válidos.", errores);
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
