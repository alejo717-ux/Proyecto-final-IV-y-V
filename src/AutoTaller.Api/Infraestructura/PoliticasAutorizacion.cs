using System.Security.Claims;
using AutoTaller.Negocio.Seguridad;

namespace AutoTaller.Api.Infraestructura;

public static class PoliticasAutorizacion
{
    public static IServiceCollection AgregarPoliticasTaller(this IServiceCollection servicios)
    {
        servicios.AddAuthorization(opciones =>
        {
            foreach (string permiso in MatrizPermisos.TodosLosPermisos())
            {
                opciones.AddPolicy(permiso, politica =>
                {
                    politica.RequireAuthenticatedUser();
                    politica.RequireAssertion(contexto =>
                    {
                        string? rol = contexto.User.FindFirstValue(ClaimTypes.Role);
                        return MatrizPermisos.TienePermiso(rol, permiso)
                            || contexto.User.HasClaim("permiso", permiso);
                    });
                });
            }
        });

        return servicios;
    }
}
