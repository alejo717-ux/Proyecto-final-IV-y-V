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
