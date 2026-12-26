namespace SAA.Application.Common.Exceptions;

/// <summary>
/// Un servicio externo (Georef, y más adelante las APIs de clima) no respondió o respondió con error.
/// Se traduce a HTTP 503: el resto del sistema sigue funcionando (RNF21, degradación controlada).
/// </summary>
public sealed class ServicioExternoNoDisponibleException(string message) : Exception(message);
