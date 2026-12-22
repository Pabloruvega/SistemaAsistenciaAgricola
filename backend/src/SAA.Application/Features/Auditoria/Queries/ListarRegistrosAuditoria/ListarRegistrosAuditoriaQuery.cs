using System.Text.Json;
using MediatR;

namespace SAA.Application.Features.Auditoria.Queries.ListarRegistrosAuditoria;

/// <summary>
/// RNF13: consulta de la bitácora, reservada al Super Administrador.
/// Paginada (del más reciente al más antiguo) y con filtros opcionales.
/// </summary>
public sealed record ListarRegistrosAuditoriaQuery(
    int Pagina = 1,
    int TamanoPagina = 20,
    string? Accion = null,
    int? UsuarioId = null,
    bool SoloSeguridad = false)
    : IRequest<PaginaAuditoria>;

public sealed record RegistroAuditoriaDto(
    int Id,
    DateTimeOffset Momento,
    string Accion,
    bool EsEventoDeSeguridad,
    int? UsuarioId,
    string? UsuarioNombre,
    string? UsuarioEmail,
    string TipoEntidad,
    int? EntidadId,
    JsonElement Detalles);

public sealed record PaginaAuditoria(IReadOnlyList<RegistroAuditoriaDto> Registros, int Total, int Pagina, int TamanoPagina);
