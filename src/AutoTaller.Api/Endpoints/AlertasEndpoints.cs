using AutoTaller.Api.Infraestructura;
using AutoTaller.Datos.Alertas;
using AutoTaller.Entidades.Alertas;
using AutoTaller.Negocio.Alertas;

namespace AutoTaller.Api.Endpoints;

public static class AlertasEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsAlertas(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/alertas")
            .WithTags("Alertas")
            .AddEndpointFilter<FiltroBitacora>();

        // Ejecuta el motor (guarda las alertas nuevas) y devuelve las no leídas -> 200.
        // La campana de la web y el Timer del escritorio lo consultan cada 60 s.
        grupo.MapGet("/", async (MotorAlertas motor) => Results.Ok(await motor.Ejecutar()))
            .RequireAuthorization("alertas.ver")
            .Produces<IEnumerable<Alerta>>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized)
            .Produces(StatusCodes.Status403Forbidden);

        // Marcar como leída -> 204 / 404
        grupo.MapPatch("/{id:int}/leida", async (int id, AlertaBD bd) =>
            await bd.MarcarLeida(id) ? Results.NoContent() : Results.NotFound())
            .RequireAuthorization("alertas.marcar_leida")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
