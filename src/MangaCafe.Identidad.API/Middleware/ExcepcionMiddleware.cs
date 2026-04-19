using System.Net;
using System.Text.Json;

namespace MangaCafe.Identidad.API.Middleware;

public class ExcepcionMiddleware(RequestDelegate next, ILogger<ExcepcionMiddleware> logger, IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (KeyNotFoundException ex)
        {
            await EscribirRespuesta(context, HttpStatusCode.NotFound, "No encontrado", ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            await EscribirRespuesta(context, HttpStatusCode.Unauthorized, "No autorizado", ex.Message);
        }
        catch (ArgumentException ex)
        {
            await EscribirRespuesta(context, HttpStatusCode.BadRequest, "Solicitud inválida", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error no manejado: {Mensaje}", ex.Message);

            var detalle = env.IsDevelopment() ? ex.ToString() : null;
            await EscribirRespuesta(context, HttpStatusCode.InternalServerError, "Error interno del servidor", detalle);
        }
    }

    private static async Task EscribirRespuesta(HttpContext context, HttpStatusCode codigo, string mensaje, string? detalle)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode  = (int)codigo;

        var respuesta = new
        {
            status  = (int)codigo,
            mensaje,
            detalle,
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(respuesta));
    }
}
