using MangaCafe.Identidad.Aplicacion.DTOs;

namespace MangaCafe.Identidad.Aplicacion.Interfaces;

public interface IUsuarioServicio
{
    Task<IEnumerable<UsuarioDto>> ObtenerTodosAsync();
    Task<UsuarioDto?> ObtenerPorIdAsync(string id);
    Task<UsuarioDto> CrearAsync(CrearUsuarioDto dto);
    Task<UsuarioDto> ActualizarAsync(string id, ActualizarUsuarioDto dto);
    Task EliminarAsync(string id);
}
