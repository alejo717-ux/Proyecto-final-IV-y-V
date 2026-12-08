using System.Globalization;
using AutoTaller.Datos.Clientes;
using AutoTaller.Entidades.Clientes;

namespace AutoTaller.Negocio.Reportes;

public sealed class ReporteClientes : ReporteBase
{
    private readonly ClienteBD clienteBD;
    private readonly VehiculoBD vehiculoBD;

    public ReporteClientes(ClienteBD clienteBD, VehiculoBD vehiculoBD)
    {
        this.clienteBD = clienteBD;
        this.vehiculoBD = vehiculoBD;
    }

    public override string Codigo => "clientes";
    protected override string Titulo => "Reporte de Clientes y Vehículos";
    protected override IReadOnlyList<string> Encabezados =>
    [
        "ClienteId", "TipoDocumento", "NumeroDocumento", "Nombre", "Telefono", "Correo", "Registrado",
        "Placa", "Marca", "Modelo", "Anio", "Color", "KmActual", "ProxMantFecha", "ProxMantKm"
    ];

    protected override async Task<IReadOnlyList<IReadOnlyList<string>>> ObtenerFilas(DateTime? desde, DateTime? hasta)
    {
        // Diccionario por id: une cada vehículo con su cliente sin recorrer una lista (O(1))
        Dictionary<int, Cliente> clientes = (await clienteBD.Listar())
            .Where(c => !desde.HasValue || c.CreadoEn.Date >= desde.Value.Date)
            .Where(c => !hasta.HasValue || c.CreadoEn.Date <= hasta.Value.Date)
            .ToDictionary(c => c.Id);

        var vehiculos = await vehiculoBD.Listar();
        var clientesConVehiculo = new HashSet<int>();
        var pares = new List<(Cliente Cliente, Vehiculo? Vehiculo)>();

        foreach (Vehiculo v in vehiculos)
        {
            if (clientes.TryGetValue(v.ClienteId, out Cliente? cliente))
            {
                pares.Add((cliente, v));
                clientesConVehiculo.Add(cliente.Id);
            }
        }

        // Clientes sin vehículos también aparecen, con las columnas del vehículo vacías
        foreach (Cliente c in clientes.Values.Where(c => !clientesConVehiculo.Contains(c.Id)))
        {
            pares.Add((c, null));
        }

        return pares
            .OrderBy(p => p.Cliente.Nombre)
            .ThenBy(p => p.Cliente.Apellido)
            .ThenBy(p => p.Vehiculo?.Placa)
            .Select(p => ArmarFila(p.Cliente, p.Vehiculo))
            .ToList();
    }

    private static IReadOnlyList<string> ArmarFila(Cliente c, Vehiculo? v) =>
    [
        c.Id.ToString(CultureInfo.InvariantCulture),
        c.TipoDocumento,
        c.NumeroDocumento,
        $"{c.Nombre} {c.Apellido}".Trim(),
        c.Telefono,
        c.Correo ?? "",
        c.CreadoEn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        v?.Placa ?? "",
        v?.Marca ?? "",
        v?.Modelo ?? "",
        v?.Anio.ToString(CultureInfo.InvariantCulture) ?? "",
        v?.Color ?? "",
        v?.KmActual.ToString(CultureInfo.InvariantCulture) ?? "",
        v?.ProxMantFecha?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "",
        v?.ProxMantKm?.ToString(CultureInfo.InvariantCulture) ?? ""
    ];
}
