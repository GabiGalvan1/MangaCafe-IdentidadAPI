using MangaCafe.Identidad.Aplicacion.DTOs;
using MangaCafe.Identidad.Aplicacion.Interfaces;
using MangaCafe.Identidad.Dominio.Entidades;
using MangaCafe.Identidad.Dominio.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace MangaCafe.Identidad.Aplicacion.Servicios;

public class AuthServicio(
    UserManager<UsuarioAplicacion> userManager,
    ITokenServicio tokenServicio,
    IRefreshTokenRepositorio refreshRepo,
    IConfiguration config) : IAuthServicio
{
    public async Task<TokenDto> LoginAsync(LoginDto dto)
    {
        var usuario = await userManager.FindByNameAsync(dto.NombreUsuario)
            ?? throw new UnauthorizedAccessException("Credenciales inválidas.");

        if (usuario.Borrado)
            throw new UnauthorizedAccessException("Credenciales inválidas.");

        if (!await userManager.CheckPasswordAsync(usuario, dto.Contrasena))
            throw new UnauthorizedAccessException("Credenciales inválidas.");

        return await GenerarTokensAsync(usuario);
    }

    public async Task<TokenDto> RefrescarTokenAsync(string refreshToken)
    {
        var token = await refreshRepo.ObtenerPorTokenAsync(refreshToken)
            ?? throw new UnauthorizedAccessException("Refresh token inválido.");

        if (!token.EstaVigente)
            throw new UnauthorizedAccessException("Refresh token expirado o revocado.");

        await refreshRepo.RevocarAsync(token);

        return await GenerarTokensAsync(token.Usuario);
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var token = await refreshRepo.ObtenerPorTokenAsync(refreshToken);
        if (token is not null && token.EstaVigente)
            await refreshRepo.RevocarAsync(token);
    }

    private async Task<TokenDto> GenerarTokensAsync(UsuarioAplicacion usuario)
    {
        var (accessToken, expiracion, scopes) = await tokenServicio.GenerarAccessTokenAsync(usuario);

        var refreshTokenValor = tokenServicio.GenerarRefreshToken();
        var diasRefresh       = int.Parse(config["Jwt:DiasRefreshToken"] ?? "7");

        await refreshRepo.CrearAsync(new RefreshToken
        {
            Token         = refreshTokenValor,
            UsuarioId     = usuario.Id,
            Expiracion    = DateTime.UtcNow.AddDays(diasRefresh),
            FechaCreacion = DateTime.UtcNow,
            Usuario       = usuario,
        });

        var roles = await userManager.GetRolesAsync(usuario);
        var rol   = roles.FirstOrDefault() ?? string.Empty;

        return new TokenDto(accessToken, refreshTokenValor, expiracion,
            usuario.UserName!, usuario.NombreCompleto, rol, scopes);
    }
}
