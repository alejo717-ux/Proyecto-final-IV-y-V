using System.Security.Claims;
using AutoTaller.Negocio.Contratos;
using AutoTaller.Negocio.Seguridad;

namespace AutoTaller.Api.Endpoints;

public static class ReportesEndpoints
{
    public static IEndpointRouteBuilder MapearEndpointsReportes(this IEndpointRouteBuilder app)
    {
        var grupo = app.MapGroup("/api/reportes")
            .WithTags("Reportes")
            .RequireAuthorization();

        grupo.MapGet("/{codigo}", async (
            string codigo,
            DateTime? desde,
            DateTime? hasta,
            IEnumerable<IReporte> reportes,
            HttpContext http) =>
        {
            string clave = codigo.Trim().ToLowerInvariant();
            var diccionario = reportes.ToDictionary(r => r.Codigo.ToLowerInvariant(), r => r);

            if (!diccionario.TryGetValue(clave, out var reporte))
                return Results.NotFound();

            string permisoRequerido = $"reportes.{clave}";
            string? rol = http.User.FindFirstValue(ClaimTypes.Role);
            bool autorizado = MatrizPermisos.TienePermiso(rol, permisoRequerido)
                || http.User.HasClaim("permiso", permisoRequerido);

            if (!autorizado)
                return Results.Forbid();

            byte[] contenidoCsv = await reporte.GenerarCsv(desde, hasta);
            string nombreArchivo = $"reporte_{clave}_{DateTime.Now:yyyyMMdd_HHmm}.csv";

            return Results.File(contenidoCsv, "text/csv; charset=utf-8", nombreArchivo);
        })
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status403Forbidden)
        .Produces(StatusCodes.Status404NotFound);

        return app;
    }
}
