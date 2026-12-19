using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

/// <summary>Adaptador EF Core del catálogo de roles (solo lectura).</summary>
public class RolRepositorio(SaaDbContext context) : IRolRepositorio
{
    public Task<Rol?> ObtenerPorNombreAsync(string nombre, CancellationToken ct = default) =>
        context.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Nombre == nombre, ct);
}
