using MangaCafe.Identidad.Aplicacion.DTOs;

namespace MangaCafe.Identidad.Aplicacion.Interfaces;

public interface IAuthServicio
{
    Task<TokenDto> LoginAsync(LoginDto dto);
    Task<TokenDto> RefrescarTokenAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}
