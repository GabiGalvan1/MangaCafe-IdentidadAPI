using System.Security.Claims;
using System.Text.Json;
using MangaCafe.Identidad.Dominio.Entidades;
using MangaCafe.Identidad.Infraestructura.Contexto;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MangaCafe.Identidad.Infraestructura.Seeder;

public class SeederIdentidad(
    IdentidadDbContexto db,
    RoleManager<IdentityRole> roleManager,
    UserManager<UsuarioAplicacion> userManager,
    ILogger<SeederIdentidad> logger)
{
    private static readonly string RutaJson = Path.Combine(
        AppContext.BaseDirectory, "Seeder", "Data", "seeding.json");

    public async Task EjecutarAsync()
    {
        await db.Database.MigrateAsync();

        var datos = await LeerJsonAsync();
        if (datos is null) return;

        await SeedearRolesAsync(datos.Roles);
        await SeedearAdminAsync(datos.UsuarioAdmin);
    }

    private async Task SeedearRolesAsync(List<RolSeeding> roles)
    {
        foreach (var rolData in roles)
        {
            if (!await roleManager.RoleExistsAsync(rolData.Nombre))
            {
                await roleManager.CreateAsync(new IdentityRole(rolData.Nombre));
                logger.LogInformation("Rol '{Rol}' creado.", rolData.Nombre);
            }

            var rol = await roleManager.FindByNameAsync(rolData.Nombre);
            if (rol is null) continue;

            var claimsActuales = await roleManager.GetClaimsAsync(rol);
            foreach (var scope in rolData.Scopes)
            {
                if (!claimsActuales.Any(c => c.Type == "scope" && c.Value == scope))
                {
                    await roleManager.AddClaimAsync(rol, new Claim("scope", scope));
                    logger.LogInformation("Scope '{Scope}' agregado al rol '{Rol}'.", scope, rolData.Nombre);
                }
            }
        }
    }

    private async Task SeedearAdminAsync(AdminSeeding admin)
    {
        if (await userManager.FindByNameAsync(admin.NombreUsuario) is not null)
        {
            logger.LogInformation("Usuario admin ya existe — seeding omitido.");
            return;
        }

        var usuario = new UsuarioAplicacion
        {
            UserName       = admin.NombreUsuario,
            NombreCompleto = admin.NombreCompleto,
            Email          = admin.Email,
            FechaAlta      = DateTime.UtcNow,
        };

        var resultado = await userManager.CreateAsync(usuario, admin.Contrasena);
        if (!resultado.Succeeded)
        {
            logger.LogError("Error creando usuario admin: {Errores}",
                string.Join(", ", resultado.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(usuario, admin.Rol);
        logger.LogInformation("Usuario admin '{Usuario}' creado con rol '{Rol}'.", admin.NombreUsuario, admin.Rol);
    }

    private async Task<DatosSeeding?> LeerJsonAsync()
    {
        if (!File.Exists(RutaJson))
        {
            logger.LogWarning("Archivo seeding.json no encontrado en: {Ruta}", RutaJson);
            return null;
        }
        var json = await File.ReadAllTextAsync(RutaJson);
        return JsonSerializer.Deserialize<DatosSeeding>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    private record DatosSeeding(List<RolSeeding> Roles, AdminSeeding UsuarioAdmin);
    private record RolSeeding(string Nombre, List<string> Scopes);
    private record AdminSeeding(string NombreUsuario, string NombreCompleto, string Email, string Contrasena, string Rol);
}
