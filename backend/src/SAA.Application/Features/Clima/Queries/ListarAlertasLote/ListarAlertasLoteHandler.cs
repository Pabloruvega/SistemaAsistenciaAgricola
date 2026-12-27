using MediatR;
using SAA.Application.Features.Clima.Common;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.Policies;

namespace SAA.Application.Features.Clima.Queries.ListarAlertasLote;

public sealed class ListarAlertasLoteHandler(ILoteRepositorio lotes, IAlertaClimaticaRepositorio alertas)
    : IRequestHandler<ListarAlertasLoteQuery, IReadOnlyList<AlertaClimaticaDto>>
{
    public async Task<IReadOnlyList<AlertaClimaticaDto>> Handle(ListarAlertasLoteQuery query, CancellationToken ct)
    {
        var lote = await lotes.ObtenerActivoPorIdAsync(query.LoteId, ct);
        if (lote is null || !PoliticaAccesoLote.PuedeVer(query.Rol, lote, query.UsuarioId))
            throw new NotFoundException(nameof(Lote), query.LoteId);

        var lista = await alertas.ListarDeLoteAsync(lote.Id, Math.Clamp(query.Limite, 1, 200), ct);
        return lista.Select(a => new AlertaClimaticaDto(
            a.Id, a.Evento, TextosClima.Nombre(a.Evento), a.FechaEvento, a.ValorPronosticado, a.Umbral,
            TextosClima.Unidad(a.Evento), a.AccionRecomendada, a.Proveedor, a.DetectadaEn, a.EmailEnviadoEn)).ToList();
    }
}
