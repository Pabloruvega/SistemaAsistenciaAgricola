namespace SAA.Application.Common.Exceptions;

/// <summary>El recurso ya existe (por ejemplo, un correo ya registrado, RF01) → HTTP 409.</summary>
public class ConflictoException(string message) : Exception(message);
