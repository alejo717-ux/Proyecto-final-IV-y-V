using AutoTaller.Entidades.Dtos;

namespace AutoTaller.Negocio.Contratos;

public interface IUsuarioServicio
{
    Task<UsuarioResumenDto?> ObtenerResumen(int usuarioId);
    Task<IReadOnlyList<RolResumenDto>> ListarRoles();
}
