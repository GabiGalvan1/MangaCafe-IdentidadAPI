namespace MangaCafe.Identidad.Aplicacion.DTOs;

public record UsuarioDto(
    string Id,
    string NombreUsuario,
    string NombreCompleto,
    string Email,
    string Rol,
    DateTime FechaAlta
);

public record CrearUsuarioDto(
    string NombreUsuario,
    string NombreCompleto,
    string Email,
    string Contrasena,
    string Rol
);

public record ActualizarUsuarioDto(
    string NombreCompleto,
    string Email,
    string Rol,
    string? NuevaContrasena
);
