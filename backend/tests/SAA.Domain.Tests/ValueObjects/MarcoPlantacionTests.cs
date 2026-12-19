using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.ValueObjects;

public class MarcoPlantacionTests
{
    [Fact]
    public void El_ancho_de_bordo_es_la_distancia_entre_surcos()
    {
        Assert.Equal(150m, MarcoPlantacion.Crear(150, 30, 1, 1).AnchoBordoCm);
    }

    [Fact]
    public void Dos_marcos_con_los_mismos_valores_son_iguales()
    {
        Assert.Equal(MarcoPlantacion.Crear(150, 30, 1, 1), MarcoPlantacion.Crear(150, 30, 1, 1));
        Assert.True(MarcoPlantacion.Crear(150, 30, 1, 1) == MarcoPlantacion.Crear(150, 30, 1, 1));
        Assert.NotEqual(MarcoPlantacion.Crear(150, 30, 1, 1), MarcoPlantacion.Crear(150, 30, 2, 1));
    }

    [Theory]
    [InlineData(0, 30, 1, 1)]
    [InlineData(150, 0, 1, 1)]
    [InlineData(150, 30, 0, 1)]
    [InlineData(150, 30, 1, 3)]
    public void Marco_invalido_lanza_DomainRuleException(decimal surcos, decimal plantas, int hileras, int cintas)
    {
        Assert.Throws<DomainRuleException>(() => MarcoPlantacion.Crear(surcos, plantas, hileras, cintas));
    }
}
