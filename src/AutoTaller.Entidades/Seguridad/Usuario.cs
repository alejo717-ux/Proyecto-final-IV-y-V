using AutoTaller.Entidades.Base;

namespace AutoTaller.Entidades.Seguridad;

public class Usuario : EntidadBase
{
    public int RolId { get; set; }
    public string UsuarioLogin { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string ClaveHash { get; set; } = string.Empty;
    public DateTime? UltimoAcceso { get; set; }

    // Campos informativos útiles al consultar con JOIN a roles
    public string? RolCodigo { get; set; }
    public string? RolNombre { get; set; }
}
