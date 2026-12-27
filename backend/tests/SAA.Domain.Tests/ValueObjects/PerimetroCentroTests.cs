using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.ValueObjects;

/// <summary>Fase 4: punto del lote con el que se pide el pronóstico.</summary>
public class PerimetroCentroTests
{
    [Fact]
    public void El_centro_es_el_promedio_de_los_vertices()
    {
        var p = Perimetro.Crear([(-31.50, -68.50), (-31.50, -68.48), (-31.52, -68.48), (-31.52, -68.50)]);
        var c = p.Centro();
        Assert.True(Math.Abs(c.Latitud - -31.51) < 1e-9);
        Assert.True(Math.Abs(c.Longitud - -68.49) < 1e-9);
    }
}
