namespace SAA.Domain.Exceptions;

/// <summary>
/// Clase base abstracta de las excepciones del dominio. Solo habla de negocio:
/// no sabe de HTTP. El GlobalExceptionHandler (Infrastructure) la traduce a 422.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
    protected DomainException(string message, Exception innerException) : base(message, innerException) { }
}
