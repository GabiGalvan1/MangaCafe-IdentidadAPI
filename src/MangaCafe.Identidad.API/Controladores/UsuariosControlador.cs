using MangaCafe.Identidad.Aplicacion.DTOs;
using MangaCafe.Identidad.Aplicacion.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MangaCafe.Identidad.API.Controladores;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosControlador(IUsuarioServicio servicio) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos() =>
        Ok(await servicio.ObtenerTodosAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(string id)
    {
        var usuario = await servicio.ObtenerPorIdAsync(id);
        return usuario is null ? NotFound() : Ok(usuario);
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CrearUsuarioDto dto)
    {
        try
        {
            var creado = await servicio.CrearAsync(dto);
            return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(string id, [FromBody] ActualizarUsuarioDto dto)
    {
        try
        {
            var actualizado = await servicio.ActualizarAsync(id, dto);
            return Ok(actualizado);
        }
        catch (KeyNotFoundException)      { return NotFound(); }
        catch (InvalidOperationException ex) { return BadRequest(new { mensaje = ex.Message }); }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(string id)
    {
        try
        {
            await servicio.EliminarAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException) { return NotFound(); }
    }
}
