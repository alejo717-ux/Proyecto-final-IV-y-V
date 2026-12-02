using AutoTaller.Datos.Seguridad;
using AutoTaller.Entidades.Dtos;
using AutoTaller.Negocio.Contratos;

namespace AutoTaller.Negocio.Seguridad;

public sealed class UsuarioServicio : IUsuarioServicio
{
    private readonly UsuarioBD usuarioBD;
    private readonly RolBD rolBD;

    public UsuarioServicio(UsuarioBD usuarioBD, RolBD rolBD)
    {
        this.usuarioBD = usuarioBD;
        this.rolBD = rolBD;
    }

    public async Task<UsuarioResumenDto?> ObtenerResumen(int usuarioId)
    {
        var usuario = await usuarioBD.ObtenerPorId(usuarioId);
        if (usuario is null || !usuario.Activo)
            return null;

        string rolCodigo = usuario.RolCodigo ?? string.Empty;
        string rolNombre = usuario.RolNombre ?? rolCodigo;
        var permisos = MatrizPermisos.ObtenerPermisos(rolCodigo).ToList();

        return new UsuarioResumenDto(
            usuario.Id,
            usuario.UsuarioLogin,
            usuario.NombreCompleto,
            usuario.Correo,
            usuario.RolId,
            rolCodigo,
            rolNombre,
            permisos);
    }

    public async Task<IReadOnlyList<RolResumenDto>> ListarRoles()
    {
        var roles = await rolBD.Listar();
        return roles
            .Select(r => new RolResumenDto(r.Id, r.Codigo, r.Nombre, r.Activo))
            .ToList();
    }
}
