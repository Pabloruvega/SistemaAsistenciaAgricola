using SAA.Domain.ValueObjects;

namespace SAA.Application.Contracts.Infrastructure;

/// <summary>
/// RNF03: superficie del lote en hectáreas. La implementación usa PostGIS:
/// ST_Area(geometría::geography) / 10000, que mide sobre el elipsoide terrestre (en metros cuadrados reales)
/// y no sobre grados, que darían un área deformada.
/// </summary>
public interface ICalculadoraSuperficie
{
    Task<decimal> CalcularHectareasAsync(Perimetro perimetro, CancellationToken ct = default);
}
