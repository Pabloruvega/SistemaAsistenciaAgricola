using SAA.Domain.Common;
using SAA.Domain.Cultivos;

namespace SAA.Application.Insumos;

/// <summary>Datos de entrada del simulador de bordos (RF11). Distancias en cm.</summary>
public sealed record SimularInsumosRequest(
    int TipoCultivoId,
    decimal SuperficieHa,
    ModalidadSiembra Modalidad,
    TipoRiego Riego,
    decimal DistanciaEntreSurcosCm,
    decimal DistanciaEntrePlantasCm,
    int HilerasPorBordo,
    int LineasCintaPorBordo);

public sealed record SimularInsumosResponse(
    string Cultivo,
    decimal AnchoBordoCm,
    ResultadoInsumos Insumos,
    string? RecomendacionCinta,
    IReadOnlyList<string> Advertencias);

/// <summary>
/// Caso de uso: calcula los insumos para un escenario sin guardar nada (RF11).
/// Orquesta el dominio: obtiene el cultivo por el puerto del repositorio y delega el cálculo
/// en CalculadoraInsumos. No conoce EF Core ni HTTP.
/// </summary>
public sealed class SimularInsumosHandler(ITipoCultivoRepository tiposCultivo)
{
    public async Task<SimularInsumosResponse> EjecutarAsync(SimularInsumosRequest req, CancellationToken ct = default)
    {
        var cultivo = await tiposCultivo.ObtenerPorIdAsync(req.TipoCultivoId, ct)
            ?? throw new DomainException($"No existe el tipo de cultivo {req.TipoCultivoId}.");

        var marco = new MarcoPlantacion(
            req.DistanciaEntreSurcosCm,
            req.DistanciaEntrePlantasCm,
            req.HilerasPorBordo,
            req.Riego == TipoRiego.Goteo ? req.LineasCintaPorBordo : 0);

        var insumos = CalculadoraInsumos.Calcular(
            req.SuperficieHa, marco, req.Riego, req.Modalidad,
            cultivo.PesoMilSemillasG, cultivo.PoderGerminativoPct);

        var advertencias = new List<string>();

        if (req.Riego != cultivo.RiegoRecomendado)
            advertencias.Add($"El riego recomendado para {cultivo.Nombre} es por {Describir(cultivo.RiegoRecomendado)}.");

        if (req.Modalidad == ModalidadSiembra.SiembraDirecta && !cultivo.PermiteCalcularKgSemilla)
            advertencias.Add("Faltan el peso de mil semillas o el poder germinativo del cultivo: no se pueden calcular los kg de semilla.");

        string? recomendacionCinta = null;
        if (req.Riego == TipoRiego.Goteo && cultivo.DistanciaEntreGoterosRecomendadaCm is { } goteros)
            recomendacionCinta = $"Cinta con goteros cada {goteros:0.##} cm";

        return new SimularInsumosResponse(cultivo.Nombre, marco.AnchoBordoCm, insumos, recomendacionCinta, advertencias);
    }

    private static string Describir(TipoRiego riego) => riego switch
    {
        TipoRiego.Goteo => "goteo",
        TipoRiego.Surco => "surco",
        _ => riego.ToString()
    };
}
