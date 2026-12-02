using AutoTaller.Entidades.Dtos;

namespace AutoTaller.Desktop.Infraestructura;

public static class SesionUsuario
{
    public static string? Token { get; private set; }
    public static DateTime? ExpiraEn { get; private set; }
    public static UsuarioResumenDto? Actual { get; private set; }

    public static bool EstaAutenticado =>
        !string.IsNullOrWhiteSpace(Token)
        && Actual is not null
        && (!ExpiraEn.HasValue || ExpiraEn.Value > DateTime.UtcNow);

    public static bool EsAdministrador =>
        EstaAutenticado && string.Equals(Actual!.RolCodigo, "ADMINISTRADOR", StringComparison.OrdinalIgnoreCase);

    public static void IniciarSesion(LoginResponseDto respuesta)
    {
        Token = respuesta.Token;
        ExpiraEn = respuesta.ExpiraEn;
        Actual = respuesta.Usuario;
    }

    public static void CerrarSesion()
    {
        Token = null;
        ExpiraEn = null;
        Actual = null;
    }

    public static bool TienePermiso(string permiso) =>
        EstaAutenticado && Actual!.Permisos.Contains(permiso, StringComparer.OrdinalIgnoreCase);
}
