namespace SAA.Domain.Interfaces;

/// <summary>
/// Confirma en una sola transacción todos los cambios de un caso de uso
/// (por ejemplo: usuario creado + token de activación). Lo implementa el DbContext.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
