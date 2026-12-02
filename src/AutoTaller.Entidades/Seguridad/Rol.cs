using AutoTaller.Entidades.Base;

namespace AutoTaller.Entidades.Seguridad;

public class Rol : EntidadBase
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
}
