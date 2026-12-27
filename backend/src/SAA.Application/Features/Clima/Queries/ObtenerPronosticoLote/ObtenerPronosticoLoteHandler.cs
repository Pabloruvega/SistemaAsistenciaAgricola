using MediatR;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.Policies;
using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Clima.Queries.ObtenerPronosticoLote;

/// <summary>
/// Orquesta: permisos (404 si no puede ver el lote) → centro del lote → pronóstico (503 si no hay proveedor)
/// → umbrales del cultivo del ciclo activo y umbrales generales → riesgos (dominio).
/// </summary>
public sealed class ObtenerPronosticoLoteHandler(
    ILoteRepositorio lotes,
    ICicloProductivoRepositorio ciclos,
    ITipoCultivoRepositorio catalogo,
    IServicioPronostico pronostico)
    : IRequestHandler<ObtenerPronosticoLoteQuery, PronosticoLoteDto>
{
    public async Task<PronosticoLoteDto> Handle(ObtenerPronosticoLoteQuery query, CancellationToken ct)
    {
        var lote = await lotes.ObtenerActivoPorIdAsync(query.LoteId, ct);
        if (lote is null || !PoliticaAccesoLote.PuedeVer(query.Rol, lote, query.UsuarioId))
            throw new NotFoundException(nameof(Lote), query.LoteId);

        var centro = lote.Perimetro.Centro();
        var obtenido = await pronostico.ObtenerPronosticoAsync(centro, query.Dias, ct);

        TipoCultivo? cultivo = null;
        var ciclo = await ciclos.ObtenerActivoDeLoteAsync(lote.Id, ct);
        if (ciclo is not null)
            cultivo = await catalogo.ObtenerPorIdAsync(ciclo.Configuracion.TipoCultivoId, ct);

        var generales = UmbralesGenerales.Provisorios;
        var riesgos = EvaluadorRiesgoClimatico.Evaluar(cultivo, obtenido.Dias, generales);

        return new PronosticoLoteDto(
            lote.Id,
            centro.Latitud,
            centro.Longitud,
            obtenido.Proveedor,
            obtenido.Dias.Select(d => new DiaPronosticoDto(d.Fecha, d.MinimaC, d.MaximaC, d.PrecipitacionMm, d.RafagaMaximaKmh)).ToList(),
            cultivo?.Nombre,
            cultivo?.UmbralHeladaC,
            cultivo?.UmbralCalorC,
            generales.LluviaIntensaMm,
            generales.VientoFuerteKmh,
            riesgos.Select(r => new RiesgoDto(r.Evento, r.Fecha, r.ValorPronosticado, r.Umbral)).ToList());
    }
}
