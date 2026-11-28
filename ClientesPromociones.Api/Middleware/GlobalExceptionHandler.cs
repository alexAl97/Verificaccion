using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;

namespace ClientesPromociones.Api.Middleware;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var (status, mensaje) = exception switch
        {
            // JSON mal formado o parámetros no válidos
            BadHttpRequestException e => (e.StatusCode, "La petición no es válida."),
            // Clave primaria o índice único repetido
            SqlException { Number: 2601 or 2627 } => (409, "El registro ya existe."),
            _ => (500, "Ocurrió un error interno.")
        };

        logger.LogError(exception, "Error en {Metodo} {Ruta}",
            context.Request.Method, context.Request.Path);

        await Results.Problem(title: mensaje, statusCode: status).ExecuteAsync(context);
        return true; // la excepción quedó atendida
    }
}