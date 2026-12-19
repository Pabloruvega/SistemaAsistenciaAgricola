using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SAA.Domain.Common;

namespace SAA.Api.Errors;

/// <summary>
/// Convierte las reglas de negocio violadas en respuestas 400 (ProblemDetails).
/// Cualquier otra excepción sigue al manejador por defecto (500).
/// </summary>
public sealed class DomainExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception ex, CancellationToken ct)
    {
        if (ex is not DomainException domainEx) return false;

        http.Response.StatusCode = StatusCodes.Status400BadRequest;
        await http.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Regla de negocio no cumplida",
            Detail = domainEx.Message
        }, ct);
        return true;
    }
}
