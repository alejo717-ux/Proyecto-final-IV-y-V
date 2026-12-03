namespace AutoTaller.Negocio.Seguridad;

public static class MatrizPermisos
{
    private static readonly string[] PermisosMaestros =
    [
        "clientes.ver", "clientes.crear", "clientes.editar", "clientes.eliminar",
        "vehiculos.ver", "vehiculos.crear", "vehiculos.editar", "vehiculos.eliminar",
        "servicios.ver", "servicios.crear", "servicios.editar", "servicios.eliminar",
        "repuestos.ver", "repuestos.crear", "repuestos.editar", "repuestos.eliminar",
        "ordenes.ver", "ordenes.crear", "ordenes.editar", "ordenes.cambiar_estado", "ordenes.cancelar",
        "alertas.ver", "alertas.marcar_leida",
        "reportes.clientes", "reportes.inventario", "reportes.ordenes", "reportes.ingresos", "reportes.auditoria",
        "bitacora.ver"
    ];

    private static readonly Dictionary<string, HashSet<string>> PorRol =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["ADMINISTRADOR"] = [.. PermisosMaestros],
            ["RECEPCIONISTA"] =
            [
                "clientes.ver", "clientes.crear", "clientes.editar",
                "vehiculos.ver", "vehiculos.crear", "vehiculos.editar",
                "servicios.ver",
                "repuestos.ver",
                "ordenes.ver", "ordenes.crear", "ordenes.editar", "ordenes.cambiar_estado",
                "alertas.ver", "alertas.marcar_leida",
                "reportes.clientes", "reportes.ordenes"
            ],
            ["MECANICO"] =
            [
                "clientes.ver",
                "vehiculos.ver",
                "servicios.ver",
                "repuestos.ver",
                "ordenes.ver", "ordenes.editar", "ordenes.cambiar_estado",
                "alertas.ver", "alertas.marcar_leida",
                "reportes.ordenes"
            ],
            ["ALMACEN"] =
            [
                "clientes.ver",
                "vehiculos.ver",
                "servicios.ver",
                "repuestos.ver", "repuestos.crear", "repuestos.editar",
                "ordenes.ver",
                "alertas.ver", "alertas.marcar_leida",
                "reportes.inventario"
            ]
        };

    public static IReadOnlyList<string> TodosLosPermisos() => PermisosMaestros;

    public static IReadOnlyCollection<string> ObtenerPermisos(string? codigoRol)
    {
        if (string.IsNullOrWhiteSpace(codigoRol))
            return [];

        return PorRol.TryGetValue(codigoRol.Trim(), out var permisos)
            ? permisos.ToArray()
            : [];
    }

    public static bool TienePermiso(string? codigoRol, string permiso)
    {
        if (string.IsNullOrWhiteSpace(codigoRol) || string.IsNullOrWhiteSpace(permiso))
            return false;

        return PorRol.TryGetValue(codigoRol.Trim(), out var permisos) && permisos.Contains(permiso);
    }
}
