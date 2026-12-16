using AutoTaller.Entidades.Base;

namespace AutoTaller.Entidades.Clientes;

public class Cliente : EntidadBase
{
    // CEDULA, RUC o PASAPORTE (CHECK en la base de datos)
    public string TipoDocumento { get; set; } = "CEDULA";
    public string NumeroDocumento { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Apellido { get; set; }
    public string Telefono { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public string? Direccion { get; set; }
}
