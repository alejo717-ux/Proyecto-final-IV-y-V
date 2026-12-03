namespace AutoTaller.Entidades.Dtos.Comunes;

public record ProblemaApi(
    string Type,
    string Title,
    int Status,
    string Detail,
    string? Instance = null,
    string? TraceId = null,
    Dictionary<string, string[]>? Errores = null
);
