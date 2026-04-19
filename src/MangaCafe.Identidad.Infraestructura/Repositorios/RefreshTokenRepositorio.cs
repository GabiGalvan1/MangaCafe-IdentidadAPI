using MangaCafe.Identidad.Dominio.Entidades;
using MangaCafe.Identidad.Dominio.Interfaces;
using MangaCafe.Identidad.Infraestructura.Contexto;
using Microsoft.EntityFrameworkCore;

namespace MangaCafe.Identidad.Infraestructura.Repositorios;

public class RefreshTokenRepositorio(IdentidadDbContexto db) : IRefreshTokenRepositorio
{
    public async Task<RefreshToken?> ObtenerPorTokenAsync(string token) =>
        await db.RefreshTokens
            .Include(r => r.Usuario)
            .FirstOrDefaultAsync(r => r.Token == token);

    public async Task CrearAsync(RefreshToken refreshToken)
    {
        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync();
    }

    public async Task RevocarAsync(RefreshToken refreshToken)
    {
        refreshToken.Revocado       = true;
        refreshToken.FechaRevocacion = DateTime.UtcNow;
        await db.SaveChangesAsync();
    }

    public async Task RevocarTodosDelUsuarioAsync(string usuarioId)
    {
        var tokens = await db.RefreshTokens
            .Where(r => r.UsuarioId == usuarioId && !r.Revocado)
            .ToListAsync();

        foreach (var t in tokens)
        {
            t.Revocado        = true;
            t.FechaRevocacion = DateTime.UtcNow;
        }
        await db.SaveChangesAsync();
    }
}
