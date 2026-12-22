using System.Text.Json;
using MediatR;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Auditoria.Queries.ListarRegistrosAuditoria;

public sealed class ListarRegistrosAuditoriaHandler(IRegistroAuditoriaRepositorio auditoria)
    : IRequestHandler<ListarRegistrosAuditoriaQuery, PaginaAuditoria>
{
    public async Task<PaginaAuditoria> Handle(ListarRegistrosAuditoriaQuery query, CancellationToken ct)
    {
        // El validator ya garantizó que la acción, si viene, es un valor válido del enum
        AccionAuditoria? accion = query.Accion is null ? null : Enum.Parse<AccionAuditoria>(query.Accion);
        var filtro = new FiltroAuditoria(accion, query.UsuarioId, query.SoloSeguridad);

        var (registros, total) = await auditoria.ListarAsync(filtro, query.Pagina, query.TamanoPagina, ct);

        return new PaginaAuditoria(registros.Select(ADto).ToList(), total, query.Pagina, query.TamanoPagina);
    }

    private static RegistroAuditoriaDto ADto(RegistroAuditoria r) => new(
        r.Id,
        r.Momento,
        r.Accion.ToString(),
        r.EsEventoDeSeguridad(),
        r.UsuarioId,
        r.Usuario?.NombreCompleto,
        r.Usuario?.Email.Value,
        r.TipoEntidad,
        r.EntidadId,
        LeerDetalles(r.Detalles));

    private static JsonElement LeerDetalles(string json)
    {
        using var documento = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json);
        return documento.RootElement.Clone(); // Clone: el elemento sobrevive al documento
    }
}
