namespace MangaCafe.Identidad.Aplicacion.DTOs;

public record LoginDto(string NombreUsuario, string Contrasena);

public record TokenDto(
    string AccessToken,
    string RefreshToken,
    DateTime Expiracion,
    string NombreUsuario,
    string NombreCompleto,
    string Rol,
    List<string> Scopes
);

public record RefreshDto(string RefreshToken);
