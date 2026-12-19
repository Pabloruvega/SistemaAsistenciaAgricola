using SAA.Domain.Common;
using SAA.Domain.Cultivos;

namespace SAA.Domain.Tests;

public class CalculadoraInsumosTests
{
    // Valores ilustrativos de la hoja de ruta: D = 150 cm, d = 30 cm, 1 hilera, 1 línea de cinta, 10 ha.
    private static readonly MarcoPlantacion MarcoEjemplo = new(150, 30, 1, 1);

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
        var r = CalculadoraInsumos.Calcular(1, new MarcoPlantacion(100, 25, 2, 2), TipoRiego.Goteo, ModalidadSiembra.Trasplante, null, null);

        Assert.Equal(80000m, r.PlantasPorHa);
        Assert.Equal(20000m, r.MetrosCintaTotal);
    }

    [Fact]
    public void El_ancho_de_bordo_es_la_distancia_entre_surcos()
    {
        Assert.Equal(150m, MarcoEjemplo.AnchoBordoCm);
    }

    [Theory]
    [InlineData(0, 30, 1, 1)]
    [InlineData(150, 0, 1, 1)]
    [InlineData(150, 30, 0, 1)]
    [InlineData(150, 30, 1, 3)]
    public void Marco_invalido_lanza_DomainException(decimal surcos, decimal plantas, int hileras, int cintas)
    {
        Assert.Throws<DomainException>(() => new MarcoPlantacion(surcos, plantas, hileras, cintas));
    }

    [Fact]
    public void Goteo_sin_lineas_de_cinta_lanza_DomainException()
    {
        var sinCinta = new MarcoPlantacion(150, 30, 1, 0);
        Assert.Throws<DomainException>(() =>
            CalculadoraInsumos.Calcular(10, sinCinta, TipoRiego.Goteo, ModalidadSiembra.Trasplante, null, null));
    }
}
