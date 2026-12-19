namespace SAA.Application.Contracts.Infrastructure;

/// <summary>
/// Hora actual en UTC. Se inyecta en lugar de usar DateTimeOffset.UtcNow directamente
/// para poder probar los casos de uso con un reloj controlado (por ejemplo, "pasaron 16 minutos").
/// </summary>
public interface IReloj
{
    DateTimeOffset AhoraUtc { get; }
}
