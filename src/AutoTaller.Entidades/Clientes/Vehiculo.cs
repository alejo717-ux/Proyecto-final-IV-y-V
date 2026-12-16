using AutoTaller.Entidades.Base;

namespace AutoTaller.Entidades.Clientes;

public class Vehiculo : EntidadBase
{
    public int ClienteId { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public string? Color { get; set; }
    public int KmActual { get; set; }

    // Columnas en BD: prox_mant_fecha y prox_mant_km
    public DateTime? ProxMantFecha { get; set; }
    public int? ProxMantKm { get; set; }

    // Campo informativo al consultar con JOIN a clientes (no se guarda)
    public string? ClienteNombre { get; set; }
}
