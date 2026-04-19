using MangaCafe.Identidad.Dominio.Entidades;

namespace MangaCafe.Identidad.Dominio.Interfaces;

public interface IRefreshTokenRepositorio
{
    Task<RefreshToken?> ObtenerPorTokenAsync(string token);
    Task CrearAsync(RefreshToken refreshToken);
    Task RevocarAsync(RefreshToken refreshToken);
    Task RevocarTodosDelUsuarioAsync(string usuarioId);
}
