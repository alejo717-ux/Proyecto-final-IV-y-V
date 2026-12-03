using AutoTaller.Entidades.Dtos;

namespace AutoTaller.Negocio.Contratos;

public interface IAuthServicio
{
    Task<LoginResponseDto> Login(LoginRequestDto solicitud);
}
