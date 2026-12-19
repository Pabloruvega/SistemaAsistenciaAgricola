namespace SAA.Domain.Exceptions;

/// <summary>Regla de negocio violada (valor fuera de rango, estado inválido, etc.) → HTTP 422.</summary>
public class DomainRuleException(string message) : DomainException(message);
