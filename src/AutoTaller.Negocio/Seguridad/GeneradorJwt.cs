using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoTaller.Entidades.Dtos;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace AutoTaller.Negocio.Seguridad;

public sealed class GeneradorJwt
{
    private readonly IConfiguration configuracion;

    public GeneradorJwt(IConfiguration configuracion)
    {
        this.configuracion = configuracion;
    }

    public (string Token, DateTime ExpiraEn) GenerarToken(UsuarioResumenDto usuario)
    {
        string claveSecreta = configuracion["Jwt:ClaveSecreta"]
            ?? throw new InvalidOperationException("Falta 'Jwt:ClaveSecreta' en la configuración.");
        string emisor = configuracion["Jwt:Emisor"] ?? "AutoTaller.Api";
        string audiencia = configuracion["Jwt:Audiencia"] ?? "AutoTaller.Clientes";
        int minutos = int.TryParse(configuracion["Jwt:MinutosExpiracion"], out int m) && m > 0 ? m : 60;

        DateTime expiraEnUtc = DateTime.UtcNow.AddMinutes(minutos);
        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveSecreta));
        var credenciales = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.UsuarioLogin),
            new("nombre_completo", usuario.NombreCompleto),
            new(ClaimTypes.Email, usuario.Correo),
            new(ClaimTypes.Role, usuario.RolCodigo),
            new("rol_id", usuario.RolId.ToString()),
            new("rol_nombre", usuario.RolNombre)
        };

        foreach (string permiso in usuario.Permisos)
        {
            claims.Add(new Claim("permiso", permiso));
        }

        var descriptor = new JwtSecurityToken(
            issuer: emisor,
            audience: audiencia,
            claims: claims,
            expires: expiraEnUtc,
            signingCredentials: credenciales);

        string token = new JwtSecurityTokenHandler().WriteToken(descriptor);
        return (token, expiraEnUtc);
    }
}
