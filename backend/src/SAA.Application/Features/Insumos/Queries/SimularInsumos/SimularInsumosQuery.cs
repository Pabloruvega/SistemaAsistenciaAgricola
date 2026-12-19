using SAA.Domain.Enums;

namespace SAA.Application.Features.Insumos.Queries.SimularInsumos;

/// <summary>
/// Query del simulador de bordos (RF11): calcula un escenario sin modificar nada.
/// Es una Query y no un Command porque solo lee y calcula. Distancias en cm.
/// (En el paso 1c se convierte en IRequest&lt;SimularInsumosResponse&gt; de MediatR.)
/// </summary>
public sealed record SimularInsumosQuery(
    int TipoCultivoId,
    decimal SuperficieHa,
    ModalidadSiembra Modalidad,
    TipoRiego Riego,
    decimal DistanciaEntreSurcosCm,
    decimal DistanciaEntrePlantasCm,
    int HilerasPorBordo,
    int LineasCintaPorBordo);
