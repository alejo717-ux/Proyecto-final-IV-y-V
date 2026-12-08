namespace AutoTaller.Api.Infraestructura;

public static class ConfigurarCors
{
    public const string NombrePolitica = "PoliticaWebLocal";

    public static IServiceCollection AgregarCorsTaller(this IServiceCollection servicios, IConfiguration configuracion)
    {
        string[] origenesPermitidos = configuracion
            .GetSection("Cors:OrigenesPermitidos")
            .Get<string[]>() ??
            [
                "http://localhost:5500",
                "http://127.0.0.1:5500"
            ];

        servicios.AddCors(opciones =>
        {
            opciones.AddPolicy(NombrePolitica, politica =>
            {
                politica
                    .WithOrigins(origenesPermitidos)
                    .AllowAnyHeader()
                    .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE", "OPTIONS")
                    .WithExposedHeaders("Content-Disposition", "Location");
            });
        });

        return servicios;
    }
}
