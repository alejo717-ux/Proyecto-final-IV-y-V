using Microsoft.OpenApi;
using MySqlConnector;

namespace AutoTaller.Api.Endpoints;

public static class SaludEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsSalud(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/salud").WithTags("Salud");

        grupo.MapGet("/", async (IConfiguration configuracion, CancellationToken ct) =>
        {
            string? cadena = configuracion.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(cadena))
            {
                return Results.Json(new
                {
                    estado = "degradado",
                    api = "activa",
                    baseDatos = "sin_configurar",
                    fechaHora = DateTime.UtcNow
                }, statusCode: StatusCodes.Status503ServiceUnavailable);
            }

            try
            {
                await using var conexion = new MySqlConnection(cadena);
                await conexion.OpenAsync(ct);

                await using var comando = new MySqlCommand("SELECT 1;", conexion);
                await comando.ExecuteScalarAsync(ct);

                return Results.Ok(new
                {
                    estado = "operativo",
                    api = "activa",
                    baseDatos = "conectada",
                    fechaHora = DateTime.UtcNow
                });
            }
            catch
            {
                return Results.Json(new
                {
                    estado = "no_disponible",
                    api = "activa",
                    baseDatos = "desconectada",
                    fechaHora = DateTime.UtcNow
                }, statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        })
        .AllowAnonymous()
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status503ServiceUnavailable);

        grupo.MapMethods("/", ["HEAD"], () => Results.Ok())
            .AllowAnonymous()
            .Produces(StatusCodes.Status200OK);

        return app;
    }
}
