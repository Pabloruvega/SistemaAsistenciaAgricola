using SAA.Application.Contracts.Infrastructure;

namespace SAA.Infrastructure.Services;

/// <summary>Reloj real del servidor, siempre en UTC (PostgreSQL guarda timestamptz en UTC).</summary>
public sealed class RelojSistema : IReloj
{
    public DateTimeOffset AhoraUtc => DateTimeOffset.UtcNow;
}
