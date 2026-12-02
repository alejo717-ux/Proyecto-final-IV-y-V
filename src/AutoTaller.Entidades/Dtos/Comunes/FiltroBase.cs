namespace AutoTaller.Entidades.Dtos.Comunes;

public record FiltroBase(
    string? Q = null,
    bool? Activo = null,
    int Page = 1,
    int PageSize = 20,
    string? Orden = null
);
