using SAA.Domain.Services;

namespace SAA.Domain.Tests.Services;

/// <summary>RF16: fecha de cosecha = siembra + ciclo, corregida por temperatura dentro de la variación del cultivo.</summary>
public class EstimadorCosechaTests
{
    private static readonly DateOnly Siembra = new(2026, 10, 15);

    /// <summary>n días desde la siembra con la misma media observada y normal en todos.</summary>
    private static (List<TemperaturaMediaDiaria>, Dictionary<DateOnly, decimal>) Dias(int n, decimal observada, decimal normal)
    {
        var obs = new List<TemperaturaMediaDiaria>();
        var nor = new Dictionary<DateOnly, decimal>();
        for (var i = 0; i < n; i++)
        {
            var f = Siembra.AddDays(i);
            obs.Add(new TemperaturaMediaDiaria(f, observada));
            nor[f] = normal;
        }
        return (obs, nor);
    }

    [Fact]
    public void Con_pocos_dias_no_corrige()
    {
        var (o, n) = Dias(6, 15m, 20m);
        var e = EstimadorCosecha.Estimar(Siembra, 120, 7, o, n);
        Assert.Equal(ResultadoAjusteCosecha.PocosDatos, e.Resultado);
        Assert.Equal(new DateOnly(2027, 2, 12), e.FechaEstimada);
        Assert.Equal(e.FechaBase, e.FechaEstimada);
        Assert.Equal(0, e.AjusteDias);
    }

    [Fact]
    public void Temperatura_igual_a_la_normal_no_mueve_la_fecha()
    {
        var (o, n) = Dias(30, 20m, 20m);
        var e = EstimadorCosecha.Estimar(Siembra, 120, 7, o, n);
        Assert.Equal(ResultadoAjusteCosecha.Ajustada, e.Resultado);
        Assert.Equal(0, e.AjusteDias);
        Assert.Equal(20m, e.TemperaturaMediaC);
        Assert.Equal(30, e.DiasConDatos);
    }

    [Fact]
    public void Mas_frio_atrasa_y_mas_calor_adelanta()
    {
        // 40 días al 90 % de la normal → avanzó 36: 4 días más tarde
        var (o, n) = Dias(40, 18m, 20m);
        Assert.Equal(4, EstimadorCosecha.Estimar(Siembra, 120, 7, o, n).AjusteDias);

        // 40 días al 110 % → 4 días antes
        (o, n) = Dias(40, 22m, 20m);
        var e = EstimadorCosecha.Estimar(Siembra, 120, 7, o, n);
        Assert.Equal(-4, e.AjusteDias);
        Assert.Equal(new DateOnly(2027, 2, 8), e.FechaEstimada);
    }

    [Fact]
    public void La_correccion_no_supera_la_variacion_del_cultivo()
    {
        var (o, n) = Dias(100, 10m, 20m); // la mitad de la normal: daría 50 días
        var e = EstimadorCosecha.Estimar(Siembra, 120, 7, o, n);
        Assert.Equal(7, e.AjusteDias);
        Assert.Equal(7, e.VariacionDias);
    }

    [Fact]
    public void Ignora_dias_sin_normal_o_anteriores_a_la_siembra()
    {
        var (o, n) = Dias(10, 18m, 20m);
        o.Add(new TemperaturaMediaDiaria(Siembra.AddDays(-3), 5m)); // antes de la siembra
        n.Remove(Siembra.AddDays(9));                                // un día sin normal
        var e = EstimadorCosecha.Estimar(Siembra, 120, 7, o, n);
        Assert.Equal(9, e.DiasConDatos);
        Assert.Equal(18m, e.TemperaturaMediaC);
    }

    [Fact]
    public void Con_normal_cercana_a_cero_no_compara()
    {
        var (o, n) = Dias(20, 3m, 0.5m);
        var e = EstimadorCosecha.Estimar(Siembra, 240, 20, o, n);
        Assert.Equal(ResultadoAjusteCosecha.SinReferencia, e.Resultado);
        Assert.Equal(0, e.AjusteDias);
    }
}
