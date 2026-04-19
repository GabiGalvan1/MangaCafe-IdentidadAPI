namespace MangaCafe.Identidad.Dominio.Entidades;

public class RefreshToken
{
    public int Id { get; set; }
    public string Token { get; set; } = string.Empty;
    public string UsuarioId { get; set; } = string.Empty;
    public DateTime Expiracion { get; set; }
    public DateTime FechaCreacion { get; set; }
    public bool Revocado { get; set; } = false;
    public DateTime? FechaRevocacion { get; set; }

    public UsuarioAplicacion Usuario { get; set; } = null!;

    public bool EstaVigente => !Revocado && DateTime.UtcNow < Expiracion;
}
