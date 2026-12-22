namespace SAA.Application.Common.Exceptions;

/// <summary>
/// La identidad es válida pero la operación no está permitida (por ejemplo, cuenta sin activar,
/// o un Administrador intentando asignar el rol de Super Administrador) → HTTP 403.
/// </summary>
public class ProhibidoException(string message) : Exception(message);
