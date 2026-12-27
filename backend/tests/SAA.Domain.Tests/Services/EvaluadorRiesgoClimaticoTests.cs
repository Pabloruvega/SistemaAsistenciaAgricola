using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.Services;

/// <summary>Fase 4: umbrales de helada y calor de cada cultivo y su comparación con el pronóstico.</summary>
public class EvaluadorRiesgoClimaticoTests
{
    private static readonly DateOnly Hoy = new(2026, 10, 1);

    private static TipoCultivo Tomate(decimal? helada = 3m, decimal? calor = 35m)
    {
        var c = TipoCultivo.Crear("Tomate para industria", 120, 7, 150, 25, 1, TipoRiego.Goteo, 30, 1, null, null, 89_800);
        c.DefinirSensibilidadClimatica(helada, calor);
        return c;
    }

    private static PronosticoDiario Dia(int dias, decimal min, decimal max) => new(Hoy.AddDays(dias), min, max);

    [Fact]
    public void Sin_riesgos_cuando_el_pronostico_esta_dentro_de_los_umbrales()
    {
        Assert.Empty(EvaluadorRiesgoClimatico.Evaluar(Tomate(), [Dia(0, 8, 28), Dia(1, 10, 30)]));
    }

    [Fact]
    public void Detecta_helada_con_minima_igual_o_menor_al_umbral()
    {
        var riesgos = EvaluadorRiesgoClimatico.Evaluar(Tomate(), [Dia(0, 3, 20), Dia(1, 3.1m, 20), Dia(2, -1.5m, 15)]);
        Assert.Equal(2, riesgos.Count);
        Assert.Equal(new RiesgoClimatico(TipoEventoClimatico.Helada, Hoy, 3m, 3m), riesgos[0]);
        Assert.Equal(new RiesgoClimatico(TipoEventoClimatico.Helada, Hoy.AddDays(2), -1.5m, 3m), riesgos[1]);
    }

    [Fact]
    public void Detecta_calor_con_maxima_igual_o_mayor_al_umbral()
    {
        var riesgos = EvaluadorRiesgoClimatico.Evaluar(Tomate(), [Dia(0, 20, 34.9m), Dia(1, 22, 35), Dia(2, 24, 39)]);
        Assert.Equal(2, riesgos.Count);
        Assert.True(riesgos.All(r => r.Evento == TipoEventoClimatico.CalorExtremo));
        Assert.Equal(Hoy.AddDays(1), riesgos[0].Fecha);
    }

    [Fact]
    public void Un_cultivo_sin_umbral_no_genera_ese_riesgo()
    {
        var ajo = Tomate(helada: null, calor: null);
        Assert.Empty(EvaluadorRiesgoClimatico.Evaluar(ajo, [Dia(0, -6, 40)]));

        var cebolla = Tomate(helada: null, calor: 30m);
        var riesgos = EvaluadorRiesgoClimatico.Evaluar(cebolla, [Dia(0, -6, 31)]);
        Assert.Equal(TipoEventoClimatico.CalorExtremo, Assert.Single(riesgos).Evento);
    }

    [Fact]
    public void Ordena_los_riesgos_por_fecha()
    {
        var riesgos = EvaluadorRiesgoClimatico.Evaluar(Tomate(), [Dia(2, 0, 20), Dia(0, 1, 20)]);
        Assert.Equal(Hoy, riesgos[0].Fecha);
    }

    [Theory]
    [InlineData(10, 5)]    // helada mayor o igual que calor
    [InlineData(-31, 35)]  // fuera de rango
    [InlineData(3, 61)]
    public void Umbrales_invalidos_lanzan(int helada, int calor)
    {
        Assert.Throws<DomainRuleException>(() => Tomate(helada, calor));
    }

    [Fact]
    public void Pronostico_con_minima_mayor_que_maxima_lanza()
    {
        Assert.Throws<DomainRuleException>(() => new PronosticoDiario(Hoy, 20, 10));
    }
}
