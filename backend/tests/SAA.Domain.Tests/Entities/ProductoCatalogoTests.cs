using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Domain.Tests.Entities;

public class ProductoCatalogoTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Se_crea_activo_y_con_el_nombre_sin_espacios_sobrantes()
    {
        var p = ProductoCatalogo.Crear("  Urea   granulada ", TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea, Ahora);
        Assert.Equal("Urea granulada", p.NombreComercial);
        Assert.True(p.Activo);
        Assert.Equal(Ahora, p.CreadoEn);
    }

    [Fact]
    public void Nombre_vacio_o_demasiado_largo_lanza()
    {
        Assert.Throws<DomainRuleException>(() => ProductoCatalogo.Crear("   ", TipoProducto.Otro, UnidadMedida.LitrosPorHectarea, Ahora));
        Assert.Throws<DomainRuleException>(() => ProductoCatalogo.Crear(new string('x', 151), TipoProducto.Otro, UnidadMedida.LitrosPorHectarea, Ahora));
    }

    [Fact]
    public void Tipo_o_unidad_fuera_del_enum_lanza()
    {
        Assert.Throws<DomainRuleException>(() => ProductoCatalogo.Crear("X", (TipoProducto)99, UnidadMedida.LitrosPorHectarea, Ahora));
        Assert.Throws<DomainRuleException>(() => ProductoCatalogo.Crear("X", TipoProducto.Otro, (UnidadMedida)99, Ahora));
    }

    [Fact]
    public void Se_desactiva_y_reactiva_pero_no_dos_veces_seguidas()
    {
        var p = ProductoCatalogo.Crear("Glifosato 48%", TipoProducto.Herbicida, UnidadMedida.LitrosPorHectarea, Ahora);
        p.Desactivar();
        Assert.False(p.Activo);
        Assert.Throws<DomainRuleException>(() => p.Desactivar());
        p.Activar();
        Assert.True(p.Activo);
        Assert.Throws<DomainRuleException>(() => p.Activar());
    }

    [Fact]
    public void Editar_cambia_los_datos_aunque_este_desactivado()
    {
        var p = ProductoCatalogo.Crear("Glifosato", TipoProducto.Herbicida, UnidadMedida.LitrosPorHectarea, Ahora);
        p.Desactivar();
        p.Editar("Glifosato 48 %", TipoProducto.Herbicida, UnidadMedida.KilosPorHectarea);
        Assert.Equal("Glifosato 48 %", p.NombreComercial);
        Assert.Equal(UnidadMedida.KilosPorHectarea, p.UnidadPorDefecto);
        Assert.False(p.Activo);
    }
}
