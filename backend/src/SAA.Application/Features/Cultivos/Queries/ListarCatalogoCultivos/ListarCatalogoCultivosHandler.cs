using MediatR;
using SAA.Domain.Entities;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Cultivos.Queries.ListarCatalogoCultivos;

/// <summary>
/// Arma el catálogo: cultivos activos y, de cada uno, sus variedades activas.
/// Los valores efectivos de cada variedad los resuelve el dominio (VariedadCultivo).
/// </summary>
public sealed class ListarCatalogoCultivosHandler(ITipoCultivoRepositorio repositorio)
    : IRequestHandler<ListarCatalogoCultivosQuery, IReadOnlyList<TipoCultivoDto>>
{
    public async Task<IReadOnlyList<TipoCultivoDto>> Handle(ListarCatalogoCultivosQuery query, CancellationToken ct)
    {
        var cultivos = (await repositorio.ListarAsync(ct)).Where(c => c.Activo).ToList();
        var ids = cultivos.Select(c => c.Id).ToList();
        var variedades = await repositorio.ListarVariedadesAsync(ids, ct);
        var porCultivo = variedades.ToLookup(v => v.TipoCultivoId);

        return cultivos
            .Select(c => AlDto(c, porCultivo[c.Id]))
            .ToList();
    }

    private static TipoCultivoDto AlDto(TipoCultivo c, IEnumerable<VariedadCultivo> variedades) => new(
        c.Id,
        c.Nombre,
        c.NombreCientifico,
        c.CicloVegetativoDias,
        c.VariacionCicloDias,
        c.DistanciaEntreSurcosRecomendadaCm,
        c.DistanciaEntrePlantasRecomendadaCm,
        c.HilerasPorBordoRecomendadas,
        c.RiegoRecomendado.ToString(),
        c.DistanciaEntreGoterosRecomendadaCm,
        c.LineasCintaPorBordoRecomendadas,
        c.PesoMilSemillasG,
        c.PoderGerminativoPct,
        c.RendimientoTipicoKgHa,
        c.MesesInicioValidos,
        variedades
            .Where(v => v.Activo)
            .OrderBy(v => v.Nombre)
            .Select(v => new VariedadCultivoDto(
                v.Id,
                v.Nombre,
                v.Obtentor,
                v.CicloEfectivoDias(c),
                v.CicloVegetativoDias is not null,
                v.VariacionEfectivaDias(c),
                v.RendimientoEfectivoKgHa(c),
                v.RendimientoTipicoKgHa is not null))
            .ToList(),
        c.UmbralHeladaC,
        c.UmbralCalorC);
}
