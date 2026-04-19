using Microsoft.AspNetCore.Identity;

namespace MangaCafe.Identidad.Dominio.Entidades;

public class UsuarioAplicacion : IdentityUser
{
    public string NombreCompleto { get; set; } = string.Empty;
    public DateTime FechaAlta { get; set; }
    public bool Borrado { get; set; } = false;
    public DateTime? FechaBorrado { get; set; }
}
