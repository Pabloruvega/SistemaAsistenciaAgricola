using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.Services;

public class CalculadoraInsumosTests
{
    // Valores ilustrativos de la hoja de ruta: D = 150 cm, d = 30 cm, 1 hilera, 1 línea de cinta, 10 ha.
    private static readonly MarcoPlantacion MarcoEjemplo = MarcoPlantacion.Crear(150, 30, 1, 1);

    [Fact]
    public void Goteo_calcula_bordo_plantas_y_cinta()
    {
        var r = CalculadoraInsumos.Calcular(10, MarcoEjemplo, TipoRiego.Goteo, ModalidadSiembra.Trasplante, null, null);

        Assert.Equal(6667m, r.MetrosBordoPorHa);
        Assert.Equal(22222m, r.PlantasPorHa);
        Assert.Equal(222222m, r.PlantasTotales);
        Assert.Equal(66667m, r.MetrosCintaTotal);
        Assert.Null(r.MetrosSurcoTotal);
        Assert.Null(r.KgSemillaTotal); // trasplante: se informan plantines, no kg
    }

    [Fact]
    public void Surco_informa_metros_de_surco_y_no_cinta()
    {
        var r = CalculadoraInsumos.Calcular(10, MarcoEjemplo, TipoRiego.Surco, ModalidadSiembra.Trasplante, null, null);

        Assert.Equal(66667m, r.MetrosSurcoTotal);
        Assert.Null(r.MetrosCintaTotal);
    }

    [Fact]
    public void Siembra_directa_calcula_kg_con_peso_mil_semillas_y_poder_germinativo()
    {
        // 222 222 plantas / 0,80 = 277 778 semillas * 4 g / 1 000 000 = 1,11 kg
        var r = CalculadoraInsumos.Calcular(10, MarcoEjemplo, TipoRiego.Surco, ModalidadSiembra.SiembraDirecta, 4m, 80m);

        Assert.Equal(1.11m, r.KgSemillaTotal);
    }

    [Fact]
    public void Dos_hileras_y_dos_lineas_de_cinta_duplican_plantas_y_cinta()
    {
        var r = CalculadoraInsumos.Calcular(1, MarcoPlantacion.Crear(100, 25, 2, 2), TipoRiego.Goteo, ModalidadSiembra.Trasplante, null, null);

        Assert.Equal(80000m, r.PlantasPorHa);
        Assert.Equal(20000m, r.MetrosCintaTotal);
    }

    [Fact]
    public void Superficie_cero_lanza_DomainRuleException()
    {
        Assert.Throws<DomainRuleException>(() =>
            CalculadoraInsumos.Calcular(0, MarcoEjemplo, TipoRiego.Goteo, ModalidadSiembra.Trasplante, null, null));
    }

    [Fact]
    public void Goteo_sin_lineas_de_cinta_lanza_DomainRuleException()
    {
        var sinCinta = MarcoPlantacion.Crear(150, 30, 1, 0);
        Assert.Throws<DomainRuleException>(() =>
            CalculadoraInsumos.Calcular(10, sinCinta, TipoRiego.Goteo, ModalidadSiembra.Trasplante, null, null));
    }
}
