using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

/// <summary>
/// Adaptador EF Core del puerto IUsuarioRepositorio.
/// Las consultas que devuelven un usuario SÍ se rastrean (sin AsNoTracking): el caso de uso
/// lo modifica (por ejemplo, suma un intento fallido) y el UnitOfWork guarda ese cambio.
/// No llama a SaveChanges: eso lo hace el caso de uso con IUnitOfWork, en una sola transacción.
/// </summary>
public class UsuarioRepositorio(SaaDbContext context) : IUsuarioRepositorio
{
    public Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<Usuario?> ObtenerPorEmailAsync(Email email, CancellationToken ct = default) =>
        context.Usuarios.Include(u => u.Rol).FirstOrDefaultAsync(u => u.Email.Value == email.Value, ct);

    public Task<bool> ExisteEmailAsync(Email email, CancellationToken ct = default) =>
        context.Usuarios.AnyAsync(u => u.Email.Value == email.Value, ct);

    public Task<bool> ExisteConRolAsync(string nombreRol, CancellationToken ct = default) =>
        context.Usuarios.AnyAsync(u => u.Rol!.Nombre == nombreRol, ct);

    public async Task<IReadOnlyList<Usuario>> ListarAsync(CancellationToken ct = default) =>
        await context.Usuarios.AsNoTracking().Include(u => u.Rol).OrderBy(u => u.NombreCompleto).ToListAsync(ct);

    public async Task AgregarAsync(Usuario usuario, CancellationToken ct = default) =>
        await context.Usuarios.AddAsync(usuario, ct);
}
