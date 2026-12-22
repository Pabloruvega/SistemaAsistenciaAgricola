using Microsoft.EntityFrameworkCore;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;
using SAA.Infrastructure.Persistence;

namespace SAA.Infrastructure.Repositories;

/// <summary>
/// Adaptador EF Core de la bitácora. Solo agrega y consulta (inmutable).
/// No llama a SaveChanges: el registro se guarda junto con el resto del caso de uso.
/// </summary>
public class RegistroAuditoriaRepositorio(SaaDbContext context) : IRegistroAuditoriaRepositorio
{
    public async Task AgregarAsync(RegistroAuditoria registro, CancellationToken ct = default) =>
        await context.RegistrosAuditoria.AddAsync(registro, ct);

    public async Task<(IReadOnlyList<RegistroAuditoria> Registros, int Total)> ListarAsync(
        FiltroAuditoria filtro, int pagina, int tamanoPagina, CancellationToken ct = default)
    {
        // AsNoTracking: es solo lectura, no hace falta que EF siga los cambios
        var consulta = context.RegistrosAuditoria.AsNoTracking();

        if (filtro.Accion is { } accion)
            consulta = consulta.Where(r => r.Accion == accion);
        if (filtro.UsuarioId is { } usuarioId)
            consulta = consulta.Where(r => r.UsuarioId == usuarioId);
        if (filtro.SoloSeguridad)
        {
            var acciones = RegistroAuditoria.AccionesDeSeguridad.ToArray();
            consulta = consulta.Where(r => acciones.Contains(r.Accion));
        }

        var total = await consulta.CountAsync(ct);

        var registros = await consulta
            .Include(r => r.Usuario)
            .OrderByDescending(r => r.Momento)
            .ThenByDescending(r => r.Id)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(ct);

        return (registros, total);
    }
}
