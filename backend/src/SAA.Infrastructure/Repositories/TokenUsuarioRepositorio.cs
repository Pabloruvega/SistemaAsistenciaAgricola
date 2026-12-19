using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

/// <summary>Adaptador EF Core de los enlaces de activación y recuperación.</summary>
public class TokenUsuarioRepositorio(SaaDbContext context) : ITokenUsuarioRepositorio
{
    public Task<TokenUsuario?> ObtenerPorHashAsync(string hashToken, TipoTokenUsuario tipo, CancellationToken ct = default) =>
        context.TokensUsuario.FirstOrDefaultAsync(t => t.HashToken == hashToken && t.Tipo == tipo, ct);

    public async Task AgregarAsync(TokenUsuario token, CancellationToken ct = default) =>
        await context.TokensUsuario.AddAsync(token, ct);

    public async Task InvalidarPendientesAsync(int usuarioId, TipoTokenUsuario tipo, DateTimeOffset ahora, CancellationToken ct = default)
    {
        // La regla de "invalidar" vive en la entidad; el repositorio solo trae los candidatos
        var pendientes = await context.TokensUsuario
            .Where(t => t.UsuarioId == usuarioId && t.Tipo == tipo && t.UsadoEn == null)
            .ToListAsync(ct);

        foreach (var token in pendientes)
            token.Invalidar(ahora);
    }
}
