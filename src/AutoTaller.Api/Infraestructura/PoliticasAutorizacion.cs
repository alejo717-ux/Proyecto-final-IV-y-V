using System.Security.Claims;
using AutoTaller.Negocio.Seguridad;

namespace AutoTaller.Api.Infraestructura;

public static class PoliticasAutorizacion
{
    private static readonly string[] PermisosTodos =
    [
        "clientes.ver", "clientes.crear", "clientes.editar", "clientes.eliminar",
        "vehiculos.ver", "vehiculos.crear", "vehiculos.editar", "vehiculos.eliminar",
        "servicios.ver", "servicios.crear", "servicios.editar", "servicios.eliminar",
        "repuestos.ver", "repuestos.crear", "repuestos.editar", "repuestos.eliminar",
        "ordenes.ver", "ordenes.crear", "ordenes.editar", "ordenes.cambiar_estado", "ordenes.cancelar",
        "alertas.ver", "alertas.marcar_leida",
        "reportes.clientes", "reportes.inventario", "reportes.ordenes", "reportes.ingresos", "reportes.auditoria",
        "bitacora.ver"
    ];

    public static IServiceCollection AgregarPoliticasTaller(this IServiceCollection servicios)
    {
        servicios.AddAuthorization(opciones =>
        {
            foreach (string permiso in PermisosTodos)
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
