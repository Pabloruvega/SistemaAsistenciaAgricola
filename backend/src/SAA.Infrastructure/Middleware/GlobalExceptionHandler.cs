using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SAA.Application.Common.Exceptions;
using SAA.Domain.Exceptions;

namespace SAA.Infrastructure.Middleware;

/// <summary>
/// Único lugar donde las excepciones se traducen a HTTP, en formato ProblemDetails (RFC 7807).
/// Así ningún controller necesita try/catch y nunca se expone el stacktrace al cliente.
///
/// Mapa de excepciones (el orden importa: las más específicas primero):
///   ValidationException (FluentValidation) → 400, con todos los errores por campo
///   NoAutorizadoException                  → 401 (credenciales, cuenta bloqueada)
///   ProhibidoException                     → 403 (cuenta sin activar, operación no permitida)
///   NotFoundException                      → 404 (va ANTES que DomainException porque hereda de ella)
///   ConflictoException                     → 409 (correo ya registrado)
///   DomainException                        → 422 (regla de negocio violada)
///   ServicioExternoNoDisponibleException   → 503 (Georef o una API de clima no responde; C01, C08)
///   cualquier otra                         → 500 (mensaje genérico; el detalle queda solo en el log)
/// </summary>
public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is ValidationException validacion)
        {
            await EscribirErroresDeValidacionAsync(httpContext, validacion, cancellationToken);
            return true;
        }

        var (statusCode, title, detail) = exception switch
        {
            NoAutorizadoException ex => (StatusCodes.Status401Unauthorized, "No autorizado", ex.Message),
            ProhibidoException ex => (StatusCodes.Status403Forbidden, "Operación no permitida", ex.Message),
            NotFoundException ex => (StatusCodes.Status404NotFound, "Recurso no encontrado", ex.Message),
            ConflictoException ex => (StatusCodes.Status409Conflict, "El recurso ya existe", ex.Message),
            DomainException ex => (StatusCodes.Status422UnprocessableEntity, "Regla de negocio no cumplida", ex.Message),
            ServicioExternoNoDisponibleException ex => (StatusCodes.Status503ServiceUnavailable, "Servicio externo no disponible", ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Ocurrió un error inesperado", (string?)null)
        };

        // Los errores esperados (4xx y 503 de servicios externos) se registran como advertencia; los inesperados, con el stacktrace completo
        if (statusCode >= StatusCodes.Status500InternalServerError && statusCode != StatusCodes.Status503ServiceUnavailable)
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

        return true;
    }

    /// <summary>400 con el campo "errors": { "Email": ["..."], "Contrasena": ["..."] } (Unidad 5, punto 4.1).</summary>
    private static async Task EscribirErroresDeValidacionAsync(HttpContext httpContext, ValidationException ex, CancellationToken ct)
    {
        var errores = ex.Errors
            .GroupBy(e => e.PropertyName)
            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(new ValidationProblemDetails(errores)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Los datos enviados no son válidos",
            Instance = httpContext.Request.Path
        }, options: null, contentType: "application/problem+json", ct);
    }
}
