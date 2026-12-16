using System.Net.Mail;
using AutoTaller.Api.Infraestructura;
using AutoTaller.Datos.Clientes;
using AutoTaller.Entidades.Clientes;
using AutoTaller.Negocio.Excepciones;

namespace AutoTaller.Api.Endpoints;

public static class ClientesEndpoints
{
    private static readonly string[] TiposDocumento = ["CEDULA", "RUC", "PASAPORTE"];

    public static IEndpointRouteBuilder MapearEndpointsClientes(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/clientes")
            .WithTags("Clientes")
            .AddEndpointFilter<FiltroBitacora>();

        // Listar -> 200
        grupo.MapGet("/", async (string? q, ClienteBD bd) => Results.Ok(await bd.Listar(q)))
            .RequireAuthorization("clientes.ver")
            .Produces<IEnumerable<Cliente>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        // Crear -> 201 (409 documento repetido lo traduce ManejadorErrores)
        grupo.MapPost("/", async (Cliente nuevo, ClienteBD bd) =>
        {
            Validar(nuevo);
            nuevo.TipoDocumento = nuevo.TipoDocumento.Trim().ToUpperInvariant();
            nuevo.Id = await bd.Insertar(nuevo);
            return Results.Created($"/api/clientes/{nuevo.Id}", nuevo);
        })
        .RequireAuthorization("clientes.crear")
        .Produces<Cliente>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        // Editar -> 204 / 404
        grupo.MapPut("/{id:int}", async (int id, Cliente datos, ClienteBD bd) =>
        {
            Validar(datos);
            datos.Id = id;
            return await bd.Actualizar(datos) ? Results.NoContent() : Results.NotFound();
        })
        .RequireAuthorization("clientes.editar")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status409Conflict)
        .Produces(StatusCodes.Status422UnprocessableEntity);

        // Baja lógica -> 204 / 404
        grupo.MapDelete("/{id:int}", async (int id, ClienteBD bd) =>
            await bd.Desactivar(id) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization("clientes.eliminar")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static void Validar(Cliente c)
    {
        var errores = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(c.TipoDocumento)
            || !TiposDocumento.Contains(c.TipoDocumento.Trim().ToUpperInvariant()))
            errores["tipoDocumento"] = [$"El tipo de documento debe ser uno de: {string.Join(", ", TiposDocumento)}."];

        Texto(errores, "numeroDocumento", "El número de documento", c.NumeroDocumento, 25, obligatorio: true);
        Texto(errores, "nombre", "El nombre", c.Nombre, 80, obligatorio: true);
        Texto(errores, "apellido", "El apellido", c.Apellido, 80, obligatorio: false);
        Texto(errores, "telefono", "El teléfono", c.Telefono, 20, obligatorio: true);
        Texto(errores, "correo", "El correo", c.Correo, 120, obligatorio: false);
        Texto(errores, "direccion", "La dirección", c.Direccion, 200, obligatorio: false);

        if (!errores.ContainsKey("correo")
            && !string.IsNullOrWhiteSpace(c.Correo)
            && !MailAddress.TryCreate(c.Correo.Trim(), out _))
            errores["correo"] = ["El correo no tiene un formato válido."];

        if (errores.Count > 0)
            throw new ValidacionException("Los datos del cliente no son válidos.", errores);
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
