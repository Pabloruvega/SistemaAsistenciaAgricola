using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Services;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.Entities;

/// <summary>Fase 3: ciclo productivo con su configuración precargada, estados y estimaciones simples.</summary>
public class CicloProductivoTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

    private static T ConId<T>(T entidad, int id) where T : BaseEntity
    {
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(entidad, id);
        return entidad;
    }

    private static Lote NuevoLote(decimal hectareas = 10m, int id = 5)
    {
        var perimetro = Perimetro.Crear([(-31.5, -68.5), (-31.5, -68.49), (-31.51, -68.49), (-31.51, -68.5)]);
        return ConId(Lote.Crear("Lote Norte", perimetro, hectareas, 1, Ahora), id);
    }

    // Tomate: goteo, 150 cm entre surcos, 25 cm entre plantas, 1 hilera, 1 cinta, 120 ± 7 días, 89 800 kg/ha
    private static TipoCultivo Tomate() => ConId(
        TipoCultivo.Crear("Tomate para industria", 120, 7, 150, 25, 1, TipoRiego.Goteo, 30, 1, null, null, 89_800,
            "Solanum lycopersicum", [9, 10, 11]), 1);

    // Cebolla: surco, 80 / 10 / 4 hileras, sin cinta
    private static TipoCultivo Cebolla() => ConId(
        TipoCultivo.Crear("Cebolla", 240, 20, 80, 10, 4, TipoRiego.Surco, null, null, 4, 85, 38_000,
            "Allium cepa", [2, 3, 4, 5]), 2);

    private static VariedadCultivo Hm1892() => ConId(
        VariedadCultivo.Crear(1, "HM 1892", "Harris Moran", 115, null, 91_400), 1);

    private static CicloProductivo PlanificarTomate(Lote? lote = null, VariedadCultivo? variedad = null,
        MarcoPlantacion? marco = null, TipoRiego? riego = null, int mes = 10) =>
        CicloProductivo.Planificar(lote ?? NuevoLote(), Tomate(), variedad, ModalidadSiembra.Trasplante, mes,
            marco, riego, creadoPorId: 1, Ahora);

    [Fact]
    public void Planificar_precarga_el_marco_y_el_riego_recomendados()
    {
        var ciclo = PlanificarTomate();
        var c = ciclo.Configuracion;

        Assert.Equal(EstadoCiclo.Planificado, ciclo.Estado);
        Assert.Equal(5, ciclo.LoteId);
        Assert.Equal(1, c.TipoCultivoId);
        Assert.Null(c.VariedadCultivoId);
        Assert.Equal(TipoRiego.Goteo, c.Riego);
        Assert.Equal(150m, c.DistanciaEntreSurcosCm);
        Assert.Equal(25m, c.DistanciaEntrePlantasCm);
        Assert.Equal(1, c.HilerasPorBordo);
        Assert.Equal(1, c.LineasCintaPorBordo);
        Assert.Equal(150m, c.AnchoBordoCm);
        Assert.Equal(10, c.MesEstimadoInicio);
    }

    [Fact]
    public void Planificar_sin_fecha_de_siembra_proyecta_rendimiento_pero_no_fecha_de_cosecha()
    {
        var ciclo = PlanificarTomate(NuevoLote(hectareas: 2.5m));
        Assert.Equal(224_500m, ciclo.RendimientoProyectadoKg); // 89 800 × 2,5
        Assert.Null(ciclo.FechaSiembra);
        Assert.Null(ciclo.FechaEstimadaCosecha);
        Assert.Null(ciclo.VariacionCosechaDias);
    }

    [Fact]
    public void Con_variedad_usa_su_rendimiento_y_su_ciclo()
    {
        var ciclo = PlanificarTomate(NuevoLote(hectareas: 1m), Hm1892());
        Assert.Equal(1, ciclo.Configuracion.VariedadCultivoId);
        Assert.Equal(91_400m, ciclo.RendimientoProyectadoKg);

        ciclo.Iniciar(new DateOnly(2026, 10, 1), NuevoLote(hectareas: 1m), Tomate(), Hm1892(), Ahora);
        Assert.Equal(new DateOnly(2027, 1, 24), ciclo.FechaEstimadaCosecha); // 1/10 + 115 días
        Assert.Equal(7, ciclo.VariacionCosechaDias);                         // la variedad no tiene: usa la del cultivo
    }

    [Fact]
    public void Riego_por_surco_en_un_cultivo_de_goteo_deja_la_cinta_en_cero()
    {
        var ciclo = PlanificarTomate(riego: TipoRiego.Surco);
        Assert.Equal(TipoRiego.Surco, ciclo.Configuracion.Riego);
        Assert.Equal(0, ciclo.Configuracion.LineasCintaPorBordo);
    }

    [Fact]
    public void Goteo_en_un_cultivo_de_surco_precarga_una_linea_de_cinta()
    {
        var ciclo = CicloProductivo.Planificar(NuevoLote(), Cebolla(), null, ModalidadSiembra.SiembraDirecta, 3,
            null, TipoRiego.Goteo, 1, Ahora);
        Assert.Equal(1, ciclo.Configuracion.LineasCintaPorBordo);
    }

    [Fact]
    public void Goteo_con_marco_propio_sin_cinta_lanza()
    {
        var marco = MarcoPlantacion.Crear(150, 25, 1, 0);
        Assert.Throws<DomainRuleException>(() => PlanificarTomate(marco: marco, riego: TipoRiego.Goteo));
    }

    [Fact]
    public void Variedad_de_otro_cultivo_lanza()
    {
        var ajo = ConId(VariedadCultivo.Crear(3, "Morado INTA"), 9);
        Assert.Throws<DomainRuleException>(() => PlanificarTomate(variedad: ajo));
    }

    [Fact]
    public void Cultivo_o_variedad_inactivos_no_se_pueden_elegir()
    {
        var tomate = Tomate();
        tomate.Desactivar();
        Assert.Throws<DomainRuleException>(() =>
            CicloProductivo.Planificar(NuevoLote(), tomate, null, ModalidadSiembra.Trasplante, 10, null, null, 1, Ahora));

        var variedad = Hm1892();
        variedad.Desactivar();
        Assert.Throws<DomainRuleException>(() => PlanificarTomate(variedad: variedad));
    }

    [Fact]
    public void Un_cultivo_desactivado_despues_de_elegirlo_se_conserva_al_editar()
    {
        var ciclo = PlanificarTomate();
        var tomate = Tomate();
        tomate.Desactivar();

        ciclo.CambiarConfiguracion(NuevoLote(), tomate, null, ModalidadSiembra.Trasplante, 10,
            MarcoPlantacion.Crear(150, 30, 1, 1), TipoRiego.Goteo, Ahora.AddDays(1));

        Assert.Equal(30m, ciclo.Configuracion.DistanciaEntrePlantasCm);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Mes_de_inicio_fuera_de_1_a_12_lanza(int mes)
    {
        Assert.Throws<DomainRuleException>(() => PlanificarTomate(mes: mes));
    }

    [Fact]
    public void Mes_fuera_de_los_recomendados_se_permite()
    {
        var ciclo = PlanificarTomate(mes: 6);
        Assert.Equal(6, ciclo.Configuracion.MesEstimadoInicio);
    }

    [Fact]
    public void Lote_eliminado_no_admite_ciclos()
    {
        var lote = NuevoLote();
        lote.Desactivar(Ahora);
        Assert.Throws<DomainRuleException>(() => PlanificarTomate(lote));
    }

    [Fact]
    public void Iniciar_pasa_a_en_curso_y_estima_la_cosecha()
    {
        var ciclo = PlanificarTomate();
        ciclo.Iniciar(new DateOnly(2026, 10, 15), NuevoLote(), Tomate(), null, Ahora);

        Assert.Equal(EstadoCiclo.EnCurso, ciclo.Estado);
        Assert.Equal(new DateOnly(2026, 10, 15), ciclo.FechaSiembra);
        Assert.Equal(new DateOnly(2027, 2, 12), ciclo.FechaEstimadaCosecha); // + 120 días
        Assert.Equal(7, ciclo.VariacionCosechaDias);
        Assert.True(ciclo.EstaActivo);
    }

    [Fact]
    public void Fecha_de_siembra_futura_lanza()
    {
        var ciclo = PlanificarTomate();
        Assert.Throws<DomainRuleException>(() =>
            ciclo.Iniciar(new DateOnly(2026, 12, 27), NuevoLote(), Tomate(), null, Ahora));
    }

    [Fact]
    public void No_se_puede_iniciar_dos_veces()
    {
        var ciclo = PlanificarTomate();
        ciclo.Iniciar(new DateOnly(2026, 10, 15), NuevoLote(), Tomate(), null, Ahora);
        Assert.Throws<DomainRuleException>(() =>
            ciclo.Iniciar(new DateOnly(2026, 10, 20), NuevoLote(), Tomate(), null, Ahora));
    }

    [Fact]
    public void En_curso_no_se_cambia_el_cultivo_pero_si_el_marco()
    {
        var ciclo = PlanificarTomate();
        ciclo.Iniciar(new DateOnly(2026, 10, 15), NuevoLote(), Tomate(), null, Ahora);

        Assert.Throws<DomainRuleException>(() => ciclo.CambiarConfiguracion(NuevoLote(), Cebolla(), null,
            ModalidadSiembra.SiembraDirecta, 3, MarcoPlantacion.Crear(80, 10, 4, 0), TipoRiego.Surco, Ahora));

        ciclo.CambiarConfiguracion(NuevoLote(), Tomate(), null, ModalidadSiembra.Trasplante, 10,
            MarcoPlantacion.Crear(160, 25, 1, 1), TipoRiego.Goteo, Ahora);
        Assert.Equal(160m, ciclo.Configuracion.DistanciaEntreSurcosCm);
    }

    [Fact]
    public void Planificado_permite_cambiar_de_cultivo_y_recalcula()
    {
        var ciclo = PlanificarTomate(NuevoLote(hectareas: 1m));
        ciclo.CambiarConfiguracion(NuevoLote(hectareas: 1m), Cebolla(), null, ModalidadSiembra.SiembraDirecta, 3,
            MarcoPlantacion.Crear(80, 10, 4, 2), TipoRiego.Surco, Ahora.AddHours(1));

        Assert.Equal(2, ciclo.Configuracion.TipoCultivoId);
        Assert.Equal(0, ciclo.Configuracion.LineasCintaPorBordo); // surco: sin cinta
        Assert.Equal(38_000m, ciclo.RendimientoProyectadoKg);
        Assert.Equal(Ahora.AddHours(1), ciclo.ActualizadoEn);
    }

    [Fact]
    public void Recalcular_con_otro_lote_o_cultivo_lanza()
    {
        var ciclo = PlanificarTomate();
        Assert.Throws<DomainRuleException>(() => ciclo.Recalcular(NuevoLote(id: 99), Tomate(), null));
        Assert.Throws<DomainRuleException>(() => ciclo.Recalcular(NuevoLote(), Cebolla(), null));
        Assert.Throws<DomainRuleException>(() => ciclo.Recalcular(NuevoLote(), Tomate(), Hm1892()));
    }

    [Fact]
    public void Recalcular_usa_la_superficie_actual_del_lote()
    {
        var ciclo = PlanificarTomate(NuevoLote(hectareas: 1m));
        ciclo.Recalcular(NuevoLote(hectareas: 3m), Tomate(), null);
        Assert.Equal(269_400m, ciclo.RendimientoProyectadoKg);
    }
}
