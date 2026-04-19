using MangaCafe.Identidad.Dominio.Entidades;

namespace MangaCafe.Identidad.Aplicacion.Interfaces;

public interface ITokenServicio
{
    Task<(string token, DateTime expiracion, List<string> scopes)> GenerarAccessTokenAsync(UsuarioAplicacion usuario);
    string GenerarRefreshToken();
}
