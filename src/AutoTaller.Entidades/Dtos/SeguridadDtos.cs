namespace AutoTaller.Entidades.Dtos;

public record LoginRequestDto(
    string UsuarioLogin,
    string Clave
);

public record LoginResponseDto(
    string Token,
    DateTime ExpiraEn,
    UsuarioResumenDto Usuario
);

public record UsuarioResumenDto(
    int Id,
    string UsuarioLogin,
    string NombreCompleto,
    string Correo,
    int RolId,
    string RolCodigo,
    string RolNombre,
    IReadOnlyList<string> Permisos
);

public record UsuarioCrearDto(
    string UsuarioLogin,
    string NombreCompleto,
    string Correo,
    string Clave,
    int RolId,
    bool Activo = true
);

public record UsuarioActualizarDto(
    string NombreCompleto,
    string Correo,
    int RolId,
    bool Activo
);

public record RolResumenDto(
    int Id,
    string Codigo,
    string Nombre,
    bool Activo
);

public record BitacoraFiltroDto(
    string? UsuarioLogin = null,
    string? Accion = null,
    string? Entidad = null,
    DateTime? Desde = null,
    DateTime? Hasta = null,
    int Page = 1,
    int PageSize = 20
);

public record BitacoraItemDto(
    long Id,
    int? UsuarioId,
    string? UsuarioLogin,
    DateTime Fecha,
    string Accion,
    string? Entidad,
    string? EntidadId,
    string? Ruta,
    short? CodigoHttp,
    string? Ip,
    string? Detalle
);
