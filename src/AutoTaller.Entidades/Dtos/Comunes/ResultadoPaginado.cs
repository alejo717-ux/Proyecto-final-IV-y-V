namespace AutoTaller.Entidades.Dtos.Comunes;

public record ResultadoPaginado<T>(
    IReadOnlyList<T> Items,
    int Total,
    int Page,
    int PageSize
);
