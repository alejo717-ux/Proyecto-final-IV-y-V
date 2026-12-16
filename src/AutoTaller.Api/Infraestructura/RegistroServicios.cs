using AutoTaller.Datos.Seguridad;
using AutoTaller.Negocio.Contratos;
using AutoTaller.Negocio.Reportes;
using AutoTaller.Negocio.Seguridad;
using AutoTaller.Datos.Clientes;
using AutoTaller.Datos.Servicios;
using AutoTaller.Datos.Inventario;
using AutoTaller.Datos.Alertas;
using AutoTaller.Negocio.Alertas;
using AutoTaller.Negocio.Clientes;
using AutoTaller.Datos.Ordenes;
using AutoTaller.Negocio.Ordenes;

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

        
        servicios.AddScoped<UsuarioBD>();
        servicios.AddScoped<BitacoraBD>();

        
        servicios.AddSingleton<GeneradorJwt>();
        servicios.AddScoped<IAuthServicio, AuthServicio>();
        servicios.AddScoped<IReporte, ReporteAuditoria>();

        servicios.AddScoped<FiltroBitacora>();

        
        // Líneas comentadas para evitar choques en Git con E2, E3 y E4:
        // Datos (E2, E3, E4)
        servicios.AddScoped<ClienteBD>();
        servicios.AddScoped<VehiculoBD>();
        servicios.AddScoped<ServicioTallerBD>();
        servicios.AddScoped<RepuestoBD>();
        servicios.AddScoped<AlertaBD>();
        servicios.AddScoped<OrdenBD>();

        // Negocio (E2, E3, E4)
        servicios.AddScoped<OrdenServicio>();
        servicios.AddScoped<MotorAlertas>();
        servicios.AddScoped<IReglaAlerta, ReglaMantenimientoProximo>();
        servicios.AddScoped<IReglaAlerta, ReglaStockBajo>();
        servicios.AddScoped<IReporte, ReporteClientes>();
        servicios.AddScoped<IReporte, ReporteInventario>();
        servicios.AddScoped<IReporte, ReporteOrdenes>();
        servicios.AddScoped<IReporte, ReporteIngresos>();
        // servicios.AddScoped<IReporte, ReporteOrdenes>();
        // servicios.AddScoped<IReporte, ReporteIngresos>();

        return servicios;
    }
}
