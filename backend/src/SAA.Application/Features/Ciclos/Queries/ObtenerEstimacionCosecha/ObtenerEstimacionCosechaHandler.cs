using MediatR;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Ciclos.Common;
using SAA.Application.Features.Clima.Common;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.Services;

namespace SAA.Application.Features.Ciclos.Queries.ObtenerEstimacionCosecha;

/// <summary>
/// Pide a la API histórica las temperaturas desde la siembra hasta ayer (o hasta la fecha base, si ya pasó)
/// y las de las mismas fechas en los 10 años anteriores, arma la normal de cada día y delega el cálculo en
/// EstimadorCosecha (dominio). Si la API no responde, devuelve la fecha del ciclo vegetativo y lo informa.
/// </summary>
public sealed class ObtenerEstimacionCosechaHandler(
    ILoteRepositorio lotes,
    ICicloProductivoRepositorio ciclos,
    ITipoCultivoRepositorio catalogo,
    IServicioClimaHistorico historico,
    IReloj reloj)
    : IRequestHandler<ObtenerEstimacionCosechaQuery, EstimacionCosechaDto>
{
    /// <summary>Años anteriores con los que se arma la temperatura normal de cada día.</summary>
    public const int AniosNormal = 10;
    /// <summary>Mínimo de años con dato para aceptar la normal de un día.</summary>
    public const int AniosMinimos = 5;

    public async Task<EstimacionCosechaDto> Handle(ObtenerEstimacionCosechaQuery query, CancellationToken ct)
    {
        var lote = await ContextoCiclo.ObtenerLoteAsync(lotes, query.LoteId, query.UsuarioId, query.Rol, paraEditar: false, ct);
        var ciclo = await ciclos.ObtenerActivoDeLoteAsync(lote.Id, ct)
            ?? throw new NotFoundException(nameof(CicloProductivo), lote.Id);

        if (ciclo.FechaSiembra is not { } siembra)
            return new EstimacionCosechaDto(null, null, null, 0, null, null, 0, "SinSiembra",
                "La fecha estimada de cosecha se calcula cuando se registra la siembra o el trasplante.");

        var (cultivo, variedad) = await ContextoCiclo.ObtenerCultivoAsync(
            catalogo, ciclo.Configuracion.TipoCultivoId, ciclo.Configuracion.VariedadCultivoId, ct);
        var cicloDias = variedad?.CicloEfectivoDias(cultivo) ?? cultivo.CicloVegetativoDias;
        var variacion = variedad?.VariacionEfectivaDias(cultivo) ?? cultivo.VariacionCicloDias;
        var fechaBase = siembra.AddDays(cicloDias);

        var ayer = DateOnly.FromDateTime(reloj.AhoraUtc.UtcDateTime).AddDays(-1);
        var hasta = ayer < fechaBase ? ayer : fechaBase.AddDays(-1);

        EstimacionCosecha estimacion;
        if (hasta < siembra)
        {
            estimacion = EstimadorCosecha.Estimar(siembra, cicloDias, variacion, [], new Dictionary<DateOnly, decimal>());
        }
        else
        {
            try
            {
                var punto = lote.Perimetro.Centro();
                var observadas = await historico.ObtenerTemperaturasMediasAsync(punto, siembra, hasta, ct);
                var pasadas = await historico.ObtenerTemperaturasMediasAsync(punto, siembra.AddYears(-AniosNormal), hasta.AddYears(-1), ct);
                estimacion = EstimadorCosecha.Estimar(siembra, cicloDias, variacion, observadas, Normales(observadas, pasadas));
            }
            catch (ServicioExternoNoDisponibleException)
            {
                return new EstimacionCosechaDto(fechaBase, fechaBase, variacion, 0, null, null, 0, "SinClima",
                    "No se pudieron obtener las temperaturas: la fecha se calcula solo con el ciclo del cultivo.");
            }
        }

        return new EstimacionCosechaDto(estimacion.FechaBase, estimacion.FechaEstimada, estimacion.VariacionDias, estimacion.AjusteDias,
            estimacion.TemperaturaMediaC, estimacion.TemperaturaNormalC, estimacion.DiasConDatos, estimacion.Resultado.ToString(),
            Mensaje(estimacion));
    }

    /// <summary>Para cada día observado, el promedio del mismo día en los años anteriores (29/2 cae en 28/2).</summary>
    public static Dictionary<DateOnly, decimal> Normales(IReadOnlyList<TemperaturaMediaDiaria> observadas, IReadOnlyList<TemperaturaMediaDiaria> pasadas)
    {
        var porFecha = pasadas.GroupBy(p => p.Fecha).ToDictionary(g => g.Key, g => g.First().MediaC);
        var normales = new Dictionary<DateOnly, decimal>();
        foreach (var o in observadas)
        {
            var valores = new List<decimal>();
            for (var k = 1; k <= AniosNormal; k++)
                if (porFecha.TryGetValue(o.Fecha.AddYears(-k), out var v)) valores.Add(v);
            if (valores.Count >= AniosMinimos) normales[o.Fecha] = valores.Average();
        }
        return normales;
    }

    public static string Mensaje(EstimacionCosecha e)
    {
        string T(decimal? v) => $"{TextosClima.Numero(v ?? 0)} °C";
        return e.Resultado switch
        {
            ResultadoAjusteCosecha.PocosDatos =>
                "Todavía hay pocos días con datos de temperatura desde la siembra: la fecha se calcula solo con el ciclo del cultivo.",
            ResultadoAjusteCosecha.SinReferencia =>
                "Las temperaturas normales de la zona son demasiado bajas para comparar: la fecha se calcula solo con el ciclo del cultivo.",
            _ when e.AjusteDias > 0 =>
                $"Desde la siembra hizo más frío que lo normal (media de {T(e.TemperaturaMediaC)} frente a {T(e.TemperaturaNormalC)}): " +
                $"la cosecha se estima {Dias(e.AjusteDias)} más tarde.",
            _ when e.AjusteDias < 0 =>
                $"Desde la siembra hizo más calor que lo normal (media de {T(e.TemperaturaMediaC)} frente a {T(e.TemperaturaNormalC)}): " +
                $"la cosecha se estima {Dias(-e.AjusteDias)} antes.",
            _ => $"La temperatura desde la siembra (media de {T(e.TemperaturaMediaC)}) fue parecida a la normal ({T(e.TemperaturaNormalC)}): " +
                 "no se corrige la fecha."
        };
    }

    private static string Dias(int n) => n == 1 ? "1 día" : $"{n} días";
}
