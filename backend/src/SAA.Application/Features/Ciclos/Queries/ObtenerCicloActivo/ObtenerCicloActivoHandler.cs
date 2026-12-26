using MediatR;
using SAA.Application.Features.Ciclos.Common;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Ciclos.Queries.ObtenerCicloActivo;

/// <summary>
/// Los insumos se calculan con la superficie ACTUAL del lote (RF10): si se editó el perímetro,
/// se ven al día. Es una consulta: no guarda nada.
/// </summary>
public sealed class ObtenerCicloActivoHandler(
    ILoteRepositorio lotes,
    ICicloProductivoRepositorio ciclos,
    ITipoCultivoRepositorio catalogo)
    : IRequestHandler<ObtenerCicloActivoQuery, CicloDto?>
{
    public async Task<CicloDto?> Handle(ObtenerCicloActivoQuery query, CancellationToken ct)
    {
        var lote = await ContextoCiclo.ObtenerLoteAsync(lotes, query.LoteId, query.UsuarioId, query.Rol, paraEditar: false, ct);
        var ciclo = await ciclos.ObtenerActivoDeLoteAsync(lote.Id, ct);
        if (ciclo is null) return null;

        var (cultivo, variedad) = await ContextoCiclo.ObtenerCultivoAsync(
            catalogo, ciclo.Configuracion.TipoCultivoId, ciclo.Configuracion.VariedadCultivoId, ct);
        // Las estimaciones se recalculan en memoria por si cambió la superficie; no se guardan desde una consulta.
        ciclo.Recalcular(lote, cultivo, variedad);
        return MapeoCiclo.ADto(ciclo, lote, cultivo, variedad, query.UsuarioId, query.Rol);
    }
}
