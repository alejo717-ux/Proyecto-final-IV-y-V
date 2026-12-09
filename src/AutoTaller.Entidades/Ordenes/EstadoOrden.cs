using System.Text.Json.Serialization;

namespace AutoTaller.Entidades.Ordenes;

/// <summary>
/// Los 5 estados de una orden. En el JSON viajan como texto ("EN_REPARACION"),
/// igual que en la columna estado de la tabla ordenes_trabajo.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EstadoOrden
{
    RECIBIDA,
    EN_REPARACION,
    LISTA,
    ENTREGADA,
    CANCELADA
}

/// <summary>Cuerpo de PATCH /api/ordenes/{id}/estado → { "estado": "LISTA" }</summary>
public record CambiarEstadoDto(EstadoOrden Estado);
