using MediatR;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Insumos.Queries.SimularInsumos;

/// <summary>
/// Caso de uso: calcula los insumos de un escenario sin guardar nada (RF11).
/// Orquesta, no inventa reglas: obtiene el cultivo por el puerto del repositorio, arma el
/// Value Object MarcoPlantacion (que valida los valores) y delega el cálculo al servicio de dominio.
/// No conoce EF Core ni HTTP.
/// </summary>
public sealed class SimularInsumosHandler(ITipoCultivoRepositorio tiposCultivo)
    : IRequestHandler<SimularInsumosQuery, SimularInsumosResponse>
{
    public async Task<SimularInsumosResponse> Handle(SimularInsumosQuery query, CancellationToken ct)
    {
        // 1. Obtener la entidad: si no existe, el caso de uso lanza NotFoundException (→ 404)
        var cultivo = await tiposCultivo.ObtenerPorIdAsync(query.TipoCultivoId, ct)
            ?? throw new NotFoundException(nameof(TipoCultivo), query.TipoCultivoId);

        // 2. El Value Object valida el marco (→ 422 si algún valor está fuera de rango)
        var marco = MarcoPlantacion.Crear(
            query.DistanciaEntreSurcosCm,
            query.DistanciaEntrePlantasCm,
            query.HilerasPorBordo,
            query.Riego == TipoRiego.Goteo ? query.LineasCintaPorBordo : 0);

        // 3. Delegar el cálculo al dominio
        var resultado = CalculadoraInsumos.Calcular(
            query.SuperficieHa, marco, query.Riego, query.Modalidad,
            cultivo.PesoMilSemillasG, cultivo.PoderGerminativoPct);

        // 4. Advertencias y recomendaciones para el usuario (RF10)
        var advertencias = new List<string>();

        if (query.Riego != cultivo.RiegoRecomendado)
            advertencias.Add($"El riego recomendado para {cultivo.Nombre} es por {Describir(cultivo.RiegoRecomendado)}.");

        if (query.Modalidad == ModalidadSiembra.SiembraDirecta && !cultivo.PermiteCalcularKgSemilla)
            advertencias.Add("Faltan el peso de mil semillas o el poder germinativo del cultivo: no se pueden calcular los kg de semilla.");

        string? recomendacionCinta = null;
        if (query.Riego == TipoRiego.Goteo && cultivo.DistanciaEntreGoterosRecomendadaCm is { } goteros)
            recomendacionCinta = $"Cinta con goteros cada {goteros:0.##} cm";

        // 5. Retornar un DTO, nunca tipos del dominio
        return new SimularInsumosResponse(
            cultivo.Nombre,
            marco.AnchoBordoCm,
            new InsumosDto(
                resultado.MetrosBordoPorHa,
                resultado.PlantasPorHa,
                resultado.PlantasTotales,
                resultado.KgSemillaTotal,
                resultado.MetrosCintaTotal,
                resultado.MetrosSurcoTotal),
            recomendacionCinta,
            advertencias);
    }

    private static string Describir(TipoRiego riego) => riego switch
    {
        TipoRiego.Goteo => "goteo",
        TipoRiego.Surco => "surco",
        _ => riego.ToString()
    };
}
