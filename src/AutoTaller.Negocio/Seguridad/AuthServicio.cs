using AutoTaller.Datos.Seguridad;
using AutoTaller.Entidades.Dtos;
using AutoTaller.Negocio.Contratos;
using AutoTaller.Negocio.Excepciones;

namespace AutoTaller.Negocio.Seguridad;

public sealed class AuthServicio : IAuthServicio
{
    private const string MensajeCredencialesInvalidas = "Credenciales inválidas.";
    private readonly UsuarioBD usuarioBD;
    private readonly GeneradorJwt generadorJwt;

    public AuthServicio(UsuarioBD usuarioBD, GeneradorJwt generadorJwt)
    {
        this.usuarioBD = usuarioBD;
        this.generadorJwt = generadorJwt;
    }

    public async Task<LoginResponseDto> Login(LoginRequestDto solicitud)
    {
        if (solicitud is null
            || string.IsNullOrWhiteSpace(solicitud.UsuarioLogin)
            || string.IsNullOrWhiteSpace(solicitud.Clave))
        {
            throw new ValidacionException("Debe ingresar el usuario y la contraseña.");
        }

        var usuario = await usuarioBD.ObtenerPorLoginOCorreo(solicitud.UsuarioLogin);
        if (usuario is null || !usuario.Activo)
        {
            throw new NoAutorizadoException(MensajeCredencialesInvalidas);
        }

        if (!HashContrasena.Verificar(solicitud.Clave, usuario.ClaveHash))
        {
            throw new NoAutorizadoException(MensajeCredencialesInvalidas);
        }

        string rolCodigo = usuario.RolCodigo ?? string.Empty;
        string rolNombre = usuario.RolNombre ?? rolCodigo;
        var permisos = MatrizPermisos.ObtenerPermisos(rolCodigo).ToList();

        var resumen = new UsuarioResumenDto(
            usuario.Id,
            usuario.UsuarioLogin,
            usuario.NombreCompleto,
            usuario.Correo,
            usuario.RolId,
            rolCodigo,
            rolNombre,
            permisos);

        var (token, expiraEn) = generadorJwt.GenerarToken(resumen);
        await usuarioBD.ActualizarUltimoAcceso(usuario.Id);

        return new LoginResponseDto(token, expiraEn, resumen);
    }
}
