using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace AutoTaller.Api.Infraestructura;

public static class ConfigurarJwt
{
    public static IServiceCollection AgregarJwtTaller(this IServiceCollection servicios, IConfiguration configuracion)
    {
        string claveSecreta = configuracion["Jwt:ClaveSecreta"]
            ?? throw new InvalidOperationException("Falta 'Jwt:ClaveSecreta' en la configuración.");
        string emisor = configuracion["Jwt:Emisor"] ?? "AutoTaller.Api";
        string audiencia = configuracion["Jwt:Audiencia"] ?? "AutoTaller.Clientes";

        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta));

        servicios
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opciones =>
            {
                opciones.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = emisor,
                    ValidateAudience = true,
                    ValidAudience = audiencia,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = llave,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        return servicios;
    }
}
