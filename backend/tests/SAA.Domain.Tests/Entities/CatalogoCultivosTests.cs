using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Domain.Tests.Entities;

/// <summary>Catálogo de cultivos (Fase 3): TipoCultivo con meses de inicio y VariedadCultivo.</summary>
public class CatalogoCultivosTests
{
    private static TipoCultivo Cebolla(int id = 2, int[]? meses = null)
    {
        var cultivo = TipoCultivo.Crear("Cebolla", 240, 20, 80, 10, 4, TipoRiego.Surco, null, null, 4, 85, 38_000,
            "Allium cepa", meses ?? [2, 3, 4, 5]);
        // El Id lo asigna la base; en la prueba se fija por reflexión
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(cultivo, id);
        return cultivo;
    }

    [Fact]
    public void Crear_cultivo_guarda_nombre_cientifico_y_meses_ordenados_sin_repetir()
    {
        var cultivo = Cebolla(meses: [5, 2, 3, 2]);
        Assert.Equal("Allium cepa", cultivo.NombreCientifico);
        Assert.Equal(new[] { 2, 3, 5 }, cultivo.MesesInicioValidos);
        Assert.True(cultivo.Activo);
    }

    [Theory]
    [InlineData(3, true)]
    [InlineData(6, false)]
    [InlineData(0, false)]
    [InlineData(13, false)]
    public void Mes_de_inicio_se_valida_contra_los_meses_del_cultivo(int mes, bool esperado)
    {
        Assert.Equal(esperado, Cebolla().EsMesDeInicioValido(mes));
    }

    [Fact]
    public void Sin_meses_cargados_cualquier_mes_es_valido()
    {
        var cultivo = TipoCultivo.Crear("Prueba", 100, 0, 100, 20, 1, TipoRiego.Surco, null, null, null, null, 1_000);
        Assert.Empty(cultivo.MesesInicioValidos);
        Assert.True(cultivo.EsMesDeInicioValido(7));
    }

    [Theory]
    [InlineData(0, 10, 1_000)]
    [InlineData(100, -1, 1_000)]
    [InlineData(100, 10, 0)]
    public void Cultivo_con_ciclo_variacion_o_rendimiento_invalidos_lanza(int ciclo, int variacion, int rendimiento)
    {
        Assert.Throws<DomainRuleException>(() =>
            TipoCultivo.Crear("Prueba", ciclo, variacion, 100, 20, 1, TipoRiego.Surco, null, null, null, null, rendimiento));
    }

    [Fact]
    public void Mes_fuera_de_rango_lanza()
    {
        Assert.Throws<DomainRuleException>(() =>
            TipoCultivo.Crear("Prueba", 100, 0, 100, 20, 1, TipoRiego.Surco, null, null, null, null, 1_000, null, [0, 3]));
    }

    [Fact]
    public void Variedad_sin_datos_propios_usa_los_del_cultivo()
    {
        var cebolla = Cebolla();
        var variedad = VariedadCultivo.Crear(2, "Navideña INTA", "INTA EEA La Consulta");
        Assert.Equal(240, variedad.CicloEfectivoDias(cebolla));
        Assert.Equal(20, variedad.VariacionEfectivaDias(cebolla));
        Assert.Equal(38_000m, variedad.RendimientoEfectivoKgHa(cebolla));
    }

    [Fact]
    public void Variedad_con_datos_propios_los_usa()
    {
        var cebolla = Cebolla();
        var variedad = VariedadCultivo.Crear(2, " Valcatorce INTA ", null, 245, 10, 40_000);
        Assert.Equal("Valcatorce INTA", variedad.Nombre);
        Assert.Equal(245, variedad.CicloEfectivoDias(cebolla));
        Assert.Equal(10, variedad.VariacionEfectivaDias(cebolla));
        Assert.Equal(40_000m, variedad.RendimientoEfectivoKgHa(cebolla));
    }

    [Fact]
    public void Variedad_de_otro_cultivo_lanza()
    {
        var variedad = VariedadCultivo.Crear(1, "HM 1892", "Harris Moran", 115, null, 91_400);
        Assert.Throws<DomainRuleException>(() => variedad.CicloEfectivoDias(Cebolla()));
    }

    [Theory]
    [InlineData(0, "X", null, null)]
    [InlineData(2, " ", null, null)]
    [InlineData(2, "X", 0, null)]
    [InlineData(2, "X", null, -1)]
    public void Variedad_invalida_lanza(int tipoCultivoId, string nombre, int? ciclo, int? variacion)
    {
        Assert.Throws<DomainRuleException>(() => VariedadCultivo.Crear(tipoCultivoId, nombre, null, ciclo, variacion));
    }

    [Fact]
    public void Variedad_con_rendimiento_cero_lanza()
    {
        Assert.Throws<DomainRuleException>(() => VariedadCultivo.Crear(2, "X", null, null, null, 0));
    }

    [Fact]
    public void Desactivar_y_activar()
    {
        var variedad = VariedadCultivo.Crear(2, "X");
        variedad.Desactivar();
        Assert.False(variedad.Activo);
        variedad.Activar();
        Assert.True(variedad.Activo);
    }
}
