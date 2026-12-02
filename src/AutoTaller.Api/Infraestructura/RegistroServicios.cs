using AutoTaller.Datos.Base;
using AutoTaller.Datos.Seguridad;
using AutoTaller.Negocio.Contratos;
using AutoTaller.Negocio.Seguridad;

namespace AutoTaller.Api.Infraestructura;

public static class RegistroServicios
{
    public static IServiceCollection AgregarServiciosBaseTaller(
        this IServiceCollection servicios,
        IConfiguration configuracion)
    {
        servicios.AgregarCorsTaller(configuracion);
        servicios.AgregarJwtTaller(configuracion);
        servicios.AgregarPoliticasTaller();

        // Datos
        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        servicios.AddScoped<RolBD>();
        servicios.AddScoped<UsuarioBD>();
        servicios.AddScoped<BitacoraBD>();

        // Negocio
        servicios.AddSingleton<GeneradorJwt>();
        servicios.AddScoped<IAuthServicio, AuthServicio>();
        servicios.AddScoped<IUsuarioServicio, UsuarioServicio>();
        servicios.AddScoped<IBitacoraServicio, BitacoraServicio>();

        // Filtros API
        servicios.AddScoped<FiltroBitacora>();

        return servicios;
    }
}
