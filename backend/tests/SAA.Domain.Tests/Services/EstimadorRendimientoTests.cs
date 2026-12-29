using SAA.Domain.Exceptions;
using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.Services;

/// <summary>RF17: rendimiento proporcional a la densidad real de plantas.</summary>
public class EstimadorRendimientoTests
{
    // Tomate: 150 cm entre surcos, 25 cm entre plantas, 1 hilera → 26 667 plantas/ha
    private static readonly MarcoPlantacion Recomendado = MarcoPlantacion.Crear(150, 25, 1, 1);

    [Fact]
    public void Con_el_marco_recomendado_da_el_rendimiento_tipico_sin_aviso()
    {
        var e = EstimadorRendimiento.Estimar(10m, Recomendado, Recomendado, 89_800m);
        Assert.Equal(89_800m, e.KgPorHa);
        Assert.Equal(898_000m, e.KgTotal);
        Assert.Equal(1m, e.FactorDensidad);
        Assert.Null(e.Advertencia);
    }

    [Fact]
    public void Con_mas_densidad_dentro_de_la_tolerancia_escala_sin_aviso()
    {
        // 25 → 22,5 cm: 11 % más plantas
        var e = EstimadorRendimiento.Estimar(2m, MarcoPlantacion.Crear(150, 22.5m, 1, 1), Recomendado, 89_800m);
        Assert.Equal(99_778m, e.KgPorHa);
        Assert.Equal(199_556m, e.KgTotal);
        Assert.Null(e.Advertencia);
    }

    [Fact]
    public void Fuera_de_la_tolerancia_avisa_con_las_densidades_y_el_porcentaje()
    {
        // 2 hileras por bordo: el doble de plantas
        var e = EstimadorRendimiento.Estimar(1m, MarcoPlantacion.Crear(150, 25, 2, 1), Recomendado, 89_800m);
        Assert.Equal(2m, e.FactorDensidad);
        Assert.Equal(179_600m, e.KgPorHa);
        Assert.NotNull(e.Advertencia);
        Assert.Contains("53.333 plantas/ha", e.Advertencia);
        Assert.Contains("100 % por encima", e.Advertencia);
        Assert.Contains("26.667 plantas/ha", e.Advertencia);
    }

    [Fact]
    public void Con_menos_densidad_avisa_por_debajo()
    {
        var e = EstimadorRendimiento.Estimar(1m, MarcoPlantacion.Crear(150, 50, 1, 1), Recomendado, 89_800m);
        Assert.Equal(44_900m, e.KgPorHa);
        Assert.Contains("50 % por debajo", e.Advertencia);
    }

    [Fact]
    public void Superficie_o_rendimiento_invalidos_lanzan()
    {
        Assert.Throws<DomainRuleException>(() => EstimadorRendimiento.Estimar(0m, Recomendado, Recomendado, 89_800m));
        Assert.Throws<DomainRuleException>(() => EstimadorRendimiento.Estimar(1m, Recomendado, Recomendado, 0m));
    }
}
