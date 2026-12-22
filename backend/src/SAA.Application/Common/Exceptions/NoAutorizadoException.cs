namespace SAA.Application.Common.Exceptions;

/// <summary>
/// No se pudo autenticar (credenciales incorrectas, cuenta bloqueada) → HTTP 401.
/// El mensaje es genérico a propósito: nunca dice si el que falló fue el correo o la contraseña (RF02).
/// </summary>
public class NoAutorizadoException(string message) : Exception(message);
