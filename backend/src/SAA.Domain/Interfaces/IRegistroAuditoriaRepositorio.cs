using SAA.Domain.Entities;
using SAA.Domain.Enums;

namespace SAA.Domain.Interfaces;

/// <summary>
/// Puerto de la bitácora (RNF13). Solo agregar y consultar: no hay métodos para modificar
/// ni borrar, porque la bitácora es inmutable.
/// </summary>
public interface IRegistroAuditoriaRepositorio
{
    Task AgregarAsync(RegistroAuditoria registro, CancellationToken ct = default);

    /// <summary>Página de registros, del más reciente al más antiguo. Incluye el Usuario.</summary>
    Task<(IReadOnlyList<RegistroAuditoria> Registros, int Total)> ListarAsync(
        FiltroAuditoria filtro, int pagina, int tamanoPagina, CancellationToken ct = default);
}

/// <summary>Filtros de la consulta de auditoría. Todos opcionales.</summary>
public sealed record FiltroAuditoria(AccionAuditoria? Accion = null, int? UsuarioId = null, bool SoloSeguridad = false);
