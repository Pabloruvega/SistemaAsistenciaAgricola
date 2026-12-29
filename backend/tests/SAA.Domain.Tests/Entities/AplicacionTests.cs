using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.Entities;

public class AplicacionTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateOnly Hoy = new(2026, 12, 28);

    private static T ConId<T>(T entidad, int id) where T : BaseEntity
    {
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(entidad, id);
        return entidad;
    }

    private static CicloProductivo Ciclo()
    {
        var perimetro = Perimetro.Crear([(-31.5, -68.5), (-31.5, -68.49), (-31.51, -68.49), (-31.51, -68.5)]);
        var lote = ConId(Lote.Crear("Lote Norte", perimetro, 10m, 1, Ahora), 5);
        var tomate = ConId(TipoCultivo.Crear("Tomate para industria", 120, 7, 150, 25, 1, TipoRiego.Goteo, 30, 1, null, null, 89_800,
            "Solanum lycopersicum", [9, 10, 11]), 1);
        return ConId(CicloProductivo.Planificar(lote, tomate, null, ModalidadSiembra.Trasplante, 10, null, null, 1, Ahora), 40);
    }

    private static ProductoCatalogo Urea() =>
        ConId(ProductoCatalogo.Crear("Urea granulada", TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea, Ahora), 7);

    [Fact]
    public void Se_registra_en_un_ciclo_planificado_antes_de_la_siembra()
    {
        var a = Aplicacion.Registrar(Ciclo(), Urea(), 150m, UnidadMedida.KilosPorHectarea, Hoy, "  Fertilización de base  ", 3, Ahora);
        Assert.Equal(40, a.CicloId);
        Assert.Equal(7, a.ProductoId);
        Assert.Equal(150m, a.Dosis);
        Assert.Equal("Fertilización de base", a.Observaciones);
        Assert.Equal(3, a.RegistradaPorId);
    }

    [Fact]
    public void Observaciones_en_blanco_quedan_vacias()
    {
        var a = Aplicacion.Registrar(Ciclo(), Urea(), 1m, UnidadMedida.KilosPorHectarea, Hoy, "   ", 3, Ahora);
        Assert.Null(a.Observaciones);
    }

    [Fact]
    public void No_admite_fecha_futura_ni_dosis_invalida()
    {
        Assert.Throws<DomainRuleException>(() => Aplicacion.Registrar(Ciclo(), Urea(), 1m, UnidadMedida.KilosPorHectarea, Hoy.AddDays(1), null, 3, Ahora));
        Assert.Throws<DomainRuleException>(() => Aplicacion.Registrar(Ciclo(), Urea(), 0m, UnidadMedida.KilosPorHectarea, Hoy, null, 3, Ahora));
        Assert.Throws<DomainRuleException>(() => Aplicacion.Registrar(Ciclo(), Urea(), 1_000_000m, UnidadMedida.KilosPorHectarea, Hoy, null, 3, Ahora));
        Assert.Throws<DomainRuleException>(() => Aplicacion.Registrar(Ciclo(), Urea(), 1.23456m, UnidadMedida.KilosPorHectarea, Hoy, null, 3, Ahora));
        Assert.Throws<DomainRuleException>(() => Aplicacion.Registrar(Ciclo(), Urea(), 1m, (UnidadMedida)99, Hoy, null, 3, Ahora));
    }

    [Fact]
    public void No_admite_producto_desactivado()
    {
        var urea = Urea();
        urea.Desactivar();
        var ex = Assert.Throws<DomainRuleException>(() => Aplicacion.Registrar(Ciclo(), urea, 1m, UnidadMedida.KilosPorHectarea, Hoy, null, 3, Ahora));
        Assert.Contains("desactivado", ex.Message);
    }

    [Fact]
    public void No_admite_un_ciclo_cosechado()
    {
        var ciclo = Ciclo();
        typeof(CicloProductivo).GetProperty(nameof(CicloProductivo.Estado))!.SetValue(ciclo, EstadoCiclo.Cosechado);
        Assert.Throws<DomainRuleException>(() => Aplicacion.Registrar(ciclo, Urea(), 1m, UnidadMedida.KilosPorHectarea, Hoy, null, 3, Ahora));
    }

    [Fact]
    public void Observaciones_demasiado_largas_lanzan()
    {
        Assert.Throws<DomainRuleException>(() =>
            Aplicacion.Registrar(Ciclo(), Urea(), 1m, UnidadMedida.KilosPorHectarea, Hoy, new string('x', 1001), 3, Ahora));
    }
}
