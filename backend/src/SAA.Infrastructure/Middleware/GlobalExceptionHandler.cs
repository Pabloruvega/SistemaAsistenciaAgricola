using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SAA.Domain.Exceptions;

namespace SAA.Infrastructure.Middleware;

/// <summary>
/// Único lugar donde las excepciones se traducen a HTTP, en formato ProblemDetails (RFC 7807).
/// Así ningún controller necesita try/catch y nunca se expone el stacktrace al cliente.
///
/// Mapa de excepciones:
///   NotFoundException   → 404 (va ANTES que DomainException porque hereda de ella)
///   DomainException     → 422 (regla de negocio violada)
///   cualquier otra      → 500 (error inesperado: mensaje genérico, detalle solo en el log)
/// En el paso 1c se agrega ValidationException (FluentValidation) → 400.
/// </summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            NotFoundException ex => (StatusCodes.Status404NotFound, "Recurso no encontrado", ex.Message),
            DomainException ex => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio no cumplida", ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado", (string?)null)
        };

        // Los errores esperados (4xx) se registran como advertencia; los inesperados, con el stacktrace completo
        if (statusCode >= StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Excepción no controlada: {Mensaje}", exception.Message);
        else
            logger.LogWarning("Solicitud rechazada ({Estado}): {Mensaje}", statusCode, exception.Message);

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        }, options: null, contentType: "application/problem+json", cancellationToken);

        return true; // la excepción quedó manejada
    }
}
