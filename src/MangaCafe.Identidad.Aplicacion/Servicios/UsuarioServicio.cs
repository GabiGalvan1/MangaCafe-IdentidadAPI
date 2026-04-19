using MangaCafe.Identidad.Aplicacion.DTOs;
using MangaCafe.Identidad.Aplicacion.Interfaces;
using MangaCafe.Identidad.Dominio.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MangaCafe.Identidad.Aplicacion.Servicios;

public class UsuarioServicio(
    UserManager<UsuarioAplicacion> userManager) : IUsuarioServicio
{
    public async Task<IEnumerable<UsuarioDto>> ObtenerTodosAsync()
    {
        var usuarios = await userManager.Users
            .Where(u => !u.Borrado)
            .OrderBy(u => u.NombreCompleto)
            .ToListAsync();

        var resultado = new List<UsuarioDto>();
        foreach (var u in usuarios)
        {
            var roles = await userManager.GetRolesAsync(u);
            resultado.Add(MapearADto(u, roles.FirstOrDefault() ?? string.Empty));
        }
        return resultado;
    }

    public async Task<UsuarioDto?> ObtenerPorIdAsync(string id)
    {
        var usuario = await userManager.FindByIdAsync(id);
        if (usuario is null || usuario.Borrado) return null;
        var roles = await userManager.GetRolesAsync(usuario);
        return MapearADto(usuario, roles.FirstOrDefault() ?? string.Empty);
    }

    public async Task<UsuarioDto> CrearAsync(CrearUsuarioDto dto)
    {
        var usuario = new UsuarioAplicacion
        {
            UserName      = dto.NombreUsuario,
            NombreCompleto = dto.NombreCompleto,
            Email         = dto.Email,
            FechaAlta     = DateTime.UtcNow,
        };

        var resultado = await userManager.CreateAsync(usuario, dto.Contrasena);
        if (!resultado.Succeeded)
            throw new InvalidOperationException(string.Join(", ", resultado.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(usuario, dto.Rol);
        return MapearADto(usuario, dto.Rol);
    }

    public async Task<UsuarioDto> ActualizarAsync(string id, ActualizarUsuarioDto dto)
    {
        var usuario = await userManager.FindByIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuario con id {id} no encontrado.");

        if (usuario.Borrado)
            throw new KeyNotFoundException($"Usuario con id {id} no encontrado.");

        usuario.NombreCompleto = dto.NombreCompleto;
        usuario.Email          = dto.Email;

        var rolesActuales = await userManager.GetRolesAsync(usuario);
        if (!rolesActuales.Contains(dto.Rol))
        {
            await userManager.RemoveFromRolesAsync(usuario, rolesActuales);
            await userManager.AddToRoleAsync(usuario, dto.Rol);
        }

        if (!string.IsNullOrWhiteSpace(dto.NuevaContrasena))
        {
            var token      = await userManager.GeneratePasswordResetTokenAsync(usuario);
            var resContrasena = await userManager.ResetPasswordAsync(usuario, token, dto.NuevaContrasena);
            if (!resContrasena.Succeeded)
                throw new InvalidOperationException(string.Join(", ", resContrasena.Errors.Select(e => e.Description)));
        }

        await userManager.UpdateAsync(usuario);
        return MapearADto(usuario, dto.Rol);
    }

    public async Task EliminarAsync(string id)
    {
        var usuario = await userManager.FindByIdAsync(id)
            ?? throw new KeyNotFoundException($"Usuario con id {id} no encontrado.");

        usuario.Borrado      = true;
        usuario.FechaBorrado = DateTime.UtcNow;
        await userManager.UpdateAsync(usuario);
    }

    private static UsuarioDto MapearADto(UsuarioAplicacion u, string rol) =>
        new(u.Id, u.UserName!, u.NombreCompleto, u.Email ?? string.Empty, rol, u.FechaAlta);
}
