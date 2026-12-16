using System.Globalization;
using AutoTaller.Datos.Clientes;
using AutoTaller.Datos.Inventario;
using AutoTaller.Datos.Ordenes;
using AutoTaller.Datos.Servicios;
using AutoTaller.Entidades.Ordenes;
using AutoTaller.Negocio.Excepciones;
using Microsoft.Extensions.Configuration;

namespace AutoTaller.Negocio.Ordenes;

/// <summary>
/// Reglas de la orden:
///  · máquina de estados con Dictionary&lt;EstadoOrden, HashSet&lt;EstadoOrden&gt;&gt; (409 si el salto no vale)
///  · el mecánico solo toca sus órdenes (403)
///  · precio congelado con CalcularPrecioVenta() al armar las líneas (polimorfismo de ItemFacturable)
///  · totales con ITBMS
/// </summary>
public class OrdenServicio
{
    // Desde → a dónde se puede ir. CANCELADA solo se alcanza por DELETE.
    private static readonly Dictionary<EstadoOrden, HashSet<EstadoOrden>> Transiciones = new()
    {
        [EstadoOrden.RECIBIDA] = new() { EstadoOrden.EN_REPARACION, EstadoOrden.CANCELADA },
        [EstadoOrden.EN_REPARACION] = new() { EstadoOrden.LISTA, EstadoOrden.CANCELADA },
        [EstadoOrden.LISTA] = new() { EstadoOrden.ENTREGADA },
        [EstadoOrden.ENTREGADA] = new(),
        [EstadoOrden.CANCELADA] = new()
    };

    private const string RolMecanico = "MECANICO";
    private const int LargoProblema = 500;
    private const int LargoDescripcion = 150;

    private readonly OrdenBD _ordenBD;
    private readonly VehiculoBD _vehiculoBD;
    private readonly ServicioTallerBD _servicioBD;
    private readonly RepuestoBD _repuestoBD;
    private readonly decimal _tasaItbms;
    private readonly int _mesesMantenimiento;
    private readonly int _kmMantenimiento;

    public OrdenServicio(
        OrdenBD ordenBD,
        VehiculoBD vehiculoBD,
        ServicioTallerBD servicioBD,
        RepuestoBD repuestoBD,
        IConfiguration configuracion)
    {
        _ordenBD = ordenBD;
        _vehiculoBD = vehiculoBD;
        _servicioBD = servicioBD;
        _repuestoBD = repuestoBD;

        // Lee "Impuestos:ItbmsPorcentaje" de appsettings.json (con respaldo a "Impuestos:Itbms")
        string? rawItbms = configuracion["Impuestos:ItbmsPorcentaje"] ?? configuracion["Impuestos:Itbms"];
        _tasaItbms = decimal.TryParse(rawItbms, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal itbms) && itbms >= 0
            ? itbms
            : 0.07m;
        if (_tasaItbms > 1m)
            _tasaItbms /= 100m; // por si lo guardaron como 7 en lugar de 0.07

        _mesesMantenimiento = int.TryParse(configuracion["Mantenimiento:Meses"], out int meses) && meses > 0
            ? meses
            : 6;

        _kmMantenimiento = int.TryParse(configuracion["Mantenimiento:Km"], out int km) && km > 0
            ? km
            : 5000;
    }

    // ---------------------------------------------------------------- consultas

    public async Task<IEnumerable<OrdenTrabajo>> Listar(string? estado, string? q)
    {
        EstadoOrden? filtro = null;
        if (!string.IsNullOrWhiteSpace(estado))
        {
            if (!Enum.TryParse(estado.Trim(), true, out EstadoOrden valor) || !Enum.IsDefined(valor))
                throw new ValidacionException($"Estado desconocido: {estado}. Usa RECIBIDA, EN_REPARACION, LISTA, ENTREGADA o CANCELADA.");
            filtro = valor;
        }

        var lista = await _ordenBD.Listar(filtro, q);
        lista.ForEach(AplicarImpuesto);
        return lista;
    }

    public async Task<OrdenTrabajo?> ObtenerPorId(int id)
    {
        var orden = await _ordenBD.ObtenerPorId(id);
        if (orden is not null) AplicarImpuesto(orden);
        return orden;
    }

    /// <summary>Lo usan ReporteOrdenes y ReporteIngresos, así el ITBMS se calcula en un solo lugar.</summary>
    public async Task<List<OrdenTrabajo>> ListarParaReporte(DateTime? desde, DateTime? hasta, bool soloEntregadas)
    {
        var lista = await _ordenBD.ListarParaReporte(desde, hasta, soloEntregadas);
        lista.ForEach(AplicarImpuesto);
        return lista;
    }

    // ---------------------------------------------------------------- escrituras

    public async Task<OrdenTrabajo> Crear(OrdenTrabajo nueva)
    {
        var vehiculo = nueva.VehiculoId > 0 ? await _vehiculoBD.ObtenerPorId(nueva.VehiculoId) : null;
        if (vehiculo is null || !vehiculo.Activo)
            throw new ValidacionException("Elige un vehículo registrado y activo.");

        ValidarEncabezado(nueva);
        if (nueva.KmIngreso < vehiculo.KmActual)
            throw new ValidacionException($"El kilometraje de ingreso no puede ser menor al registrado del vehículo ({vehiculo.KmActual} km).");

        var orden = new OrdenTrabajo
        {
            VehiculoId = nueva.VehiculoId,
            MecanicoId = nueva.MecanicoId is > 0 ? nueva.MecanicoId : null,
            Estado = EstadoOrden.RECIBIDA,
            KmIngreso = nueva.KmIngreso,
            Problema = nueva.Problema.Trim(),
            FechaIngreso = DateTime.Now,
            Activo = true,
            Lineas = await ArmarLineas(nueva.Lineas, new List<DetalleOrden>())
        };

        int id = await _ordenBD.Insertar(orden);
        return (await ObtenerPorId(id))!;
    }

    /// <summary>PUT: cambia problema, km, mecánico y reemplaza las líneas. false = no existe (404).</summary>
    public async Task<bool> Actualizar(int id, OrdenTrabajo datos, int? usuarioId, string? rol)
    {
        var actual = await _ordenBD.ObtenerPorId(id);
        if (actual is null) return false;

        ComprobarDueno(actual, usuarioId, rol);
        if (!actual.Activo || actual.Estado is EstadoOrden.ENTREGADA or EstadoOrden.CANCELADA)
            throw new ConflictoException($"La orden #{id} ya está {actual.Estado} y no se puede editar.");

        ValidarEncabezado(datos);
        actual.KmIngreso = datos.KmIngreso;
        actual.Problema = datos.Problema.Trim();
        if (!EsMecanico(rol)) // el mecánico no se reasigna órdenes
            actual.MecanicoId = datos.MecanicoId is > 0 ? datos.MecanicoId : null;
        actual.Lineas = await ArmarLineas(datos.Lineas, actual.Lineas);

        if (!await _ordenBD.Actualizar(actual))
            throw new ConflictoException($"La orden #{id} cambió de estado mientras la editabas. Recárgala.");
        return true;
    }

    /// <summary>PATCH estado. false = no existe (404).</summary>
    public async Task<bool> CambiarEstado(int id, EstadoOrden nuevo, int? usuarioId, string? rol)
    {
        if (nuevo == EstadoOrden.CANCELADA)
            throw new ValidacionException("Para cancelar una orden usa DELETE /api/ordenes/{id}.");

        var actual = await _ordenBD.ObtenerPorId(id);
        if (actual is null) return false;

        ComprobarDueno(actual, usuarioId, rol);
        ValidarTransicion(actual.Estado, nuevo);

        if (nuevo == EstadoOrden.ENTREGADA)
        {
            var motivo = await _ordenBD.Entregar(
                id,
                actual.VehiculoId,
                actual.KmIngreso,
                _mesesMantenimiento,
                _kmMantenimiento);
            if (motivo is not null) throw new ConflictoException(motivo);
        }
        else if (!await _ordenBD.CambiarEstado(id, actual.Estado, nuevo))
        {
            throw new ConflictoException($"La orden #{id} cambió de estado mientras tanto. Recárgala.");
        }
        return true;
    }

    /// <summary>DELETE: baja lógica con estado CANCELADA. false = no existe (404).</summary>
    public async Task<bool> Cancelar(int id)
    {
        var actual = await _ordenBD.ObtenerPorId(id);
        if (actual is null) return false;

        ValidarTransicion(actual.Estado, EstadoOrden.CANCELADA);
        if (!await _ordenBD.Cancelar(id, actual.Estado))
            throw new ConflictoException($"La orden #{id} cambió de estado mientras tanto. Recárgala.");
        return true;
    }

    // ---------------------------------------------------------------- reglas

    private static void ValidarTransicion(EstadoOrden desde, EstadoOrden hacia)
    {
        if (!Transiciones[desde].Contains(hacia))
            throw new ConflictoException($"Una orden {desde} no puede pasar a {hacia}.");
    }

    private static bool EsMecanico(string? rol) =>
        string.Equals(rol, RolMecanico, StringComparison.OrdinalIgnoreCase);

    private static void ComprobarDueno(OrdenTrabajo orden, int? usuarioId, string? rol)
    {
        if (EsMecanico(rol) && (usuarioId is null || orden.MecanicoId != usuarioId))
            throw new NoAutorizadoException("Solo puedes modificar las órdenes que tienes asignadas.", 403);
    }

    private static void ValidarEncabezado(OrdenTrabajo datos)
    {
        if (string.IsNullOrWhiteSpace(datos.Problema))
            throw new ValidacionException("Describe el problema que reporta el cliente.");
        if (datos.Problema.Trim().Length > LargoProblema)
            throw new ValidacionException($"El problema admite hasta {LargoProblema} caracteres.");
        if (datos.KmIngreso < 0)
            throw new ValidacionException("El kilometraje de ingreso no puede ser negativo.");
    }

    /// <summary>
    /// Convierte lo que manda el cliente en líneas con precio congelado.
    /// Si el servicio o repuesto ya estaba en la orden, conserva su precio anterior;
    /// si es nuevo, toma el precio de hoy con CalcularPrecioVenta().
    /// </summary>
    private async Task<List<DetalleOrden>> ArmarLineas(List<DetalleOrden>? pedidas, List<DetalleOrden> anteriores)
    {
        var congelados = new Dictionary<string, decimal>();
        foreach (var linea in anteriores)
            congelados.TryAdd(Clave(linea.ServicioId, linea.RepuestoId), linea.PrecioUnitario);

        var resultado = new List<DetalleOrden>();
        int numero = 0;
        foreach (var pedida in pedidas ?? new List<DetalleOrden>())
        {
            numero++;
            bool esServicio = pedida.ServicioId is > 0;
            bool esRepuesto = pedida.RepuestoId is > 0;
            if (esServicio == esRepuesto)
                throw new ValidacionException($"Línea {numero}: indica un servicio o un repuesto (solo uno).");
            if (pedida.Cantidad <= 0)
                throw new ValidacionException($"Línea {numero}: la cantidad debe ser mayor que 0.");

            string nombre;
            decimal precioHoy;
            if (esServicio)
            {
                var servicio = await _servicioBD.ObtenerPorId(pedida.ServicioId!.Value)
                    ?? throw new ValidacionException($"Línea {numero}: el servicio {pedida.ServicioId} no existe.");
                nombre = servicio.Nombre;
                precioHoy = servicio.CalcularPrecioVenta();
            }
            else
            {
                var repuesto = await _repuestoBD.ObtenerPorId(pedida.RepuestoId!.Value)
                    ?? throw new ValidacionException($"Línea {numero}: el repuesto {pedida.RepuestoId} no existe.");
                nombre = repuesto.Nombre;
                precioHoy = repuesto.CalcularPrecioVenta();
            }

            string descripcion = string.IsNullOrWhiteSpace(pedida.Descripcion) ? nombre : pedida.Descripcion.Trim();
            if (descripcion.Length > LargoDescripcion)
                throw new ValidacionException($"Línea {numero}: la descripción admite hasta {LargoDescripcion} caracteres.");

            var clave = Clave(pedida.ServicioId, pedida.RepuestoId);
            resultado.Add(new DetalleOrden
            {
                ServicioId = esServicio ? pedida.ServicioId : null,
                RepuestoId = esRepuesto ? pedida.RepuestoId : null,
                Descripcion = descripcion,
                Cantidad = pedida.Cantidad,
                PrecioUnitario = congelados.TryGetValue(clave, out var precioAnterior)
                    ? precioAnterior
                    : Math.Round(precioHoy, 2, MidpointRounding.AwayFromZero)
            });
        }
        return resultado;
    }

    private static string Clave(int? servicioId, int? repuestoId) =>
        servicioId is > 0 ? $"S{servicioId}" : $"R{repuestoId}";

    private void AplicarImpuesto(OrdenTrabajo orden)
    {
        if (orden.Lineas.Count > 0)
            orden.Subtotal = orden.Lineas.Sum(l => l.Importe);
        orden.Itbms = Math.Round(orden.Subtotal * _tasaItbms, 2, MidpointRounding.AwayFromZero);
        orden.Total = orden.Subtotal + orden.Itbms;
    }
}
