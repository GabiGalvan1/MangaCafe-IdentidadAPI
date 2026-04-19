using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MangaCafe.Identidad.Aplicacion.Interfaces;
using MangaCafe.Identidad.Dominio.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace MangaCafe.Identidad.Aplicacion.Servicios;

public class TokenServicio(
    UserManager<UsuarioAplicacion> userManager,
    RoleManager<IdentityRole> roleManager,
    IConfiguration config) : ITokenServicio
{
    public async Task<(string token, DateTime expiracion, List<string> scopes)> GenerarAccessTokenAsync(UsuarioAplicacion usuario)
    {
        var roles = await userManager.GetRolesAsync(usuario);
        var rol   = roles.FirstOrDefault() ?? string.Empty;

        var scopesClaims = new List<Claim>();
        if (!string.IsNullOrEmpty(rol))
        {
            var identityRole = await roleManager.FindByNameAsync(rol);
            if (identityRole is not null)
                scopesClaims = (await roleManager.GetClaimsAsync(identityRole))
                    .Where(c => c.Type == "scope")
                    .ToList();
        }

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,        usuario.Id),
            new(JwtRegisteredClaimNames.UniqueName, usuario.UserName!),
            new(JwtRegisteredClaimNames.Jti,        Guid.NewGuid().ToString()),
            new(ClaimTypes.Name,                    usuario.UserName!),
            new(ClaimTypes.Role,                    rol),
        };
        claims.AddRange(scopesClaims);

        var clave      = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Clave"]!));
        var creds      = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);
        var minutos    = int.Parse(config["Jwt:MinutosExpiracion"] ?? "30");
        var expiracion = DateTime.UtcNow.AddMinutes(minutos);

        var jwt = new JwtSecurityToken(
            issuer:             config["Jwt:Emisor"],
            audience:           config["Jwt:Audiencia"],
            claims:             claims,
            expires:            expiracion,
            signingCredentials: creds
        );

        var scopes = scopesClaims.Select(c => c.Value).ToList();
        return (new JwtSecurityTokenHandler().WriteToken(jwt), expiracion, scopes);
    }

    public string GenerarRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }
}
