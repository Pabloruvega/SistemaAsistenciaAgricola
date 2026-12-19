namespace SAA.Domain.Common;

/// <summary>
/// Se lanza cuando se viola una regla de negocio del dominio
/// (por ejemplo, un valor de marco de plantación fuera de rango).
/// La capa de presentación la traduce a una respuesta HTTP 400.
/// </summary>
public class DomainException(string message) : Exception(message);
