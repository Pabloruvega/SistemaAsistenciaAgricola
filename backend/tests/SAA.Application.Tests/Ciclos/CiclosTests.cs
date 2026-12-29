using SAA.Application.Common.Exceptions;
using SAA.Application.Features.Ciclos.Commands.IniciarCiclo;
using SAA.Application.Features.Ciclos.Commands.ModificarConfiguracion;
using SAA.Application.Features.Ciclos.Commands.PlanificarCiclo;
using SAA.Application.Features.Ciclos.Common;
using SAA.Application.Features.Ciclos.Queries.ObtenerCicloActivo;
using SAA.Application.Features.Ciclos.Queries.ObtenerEstimacionCosecha;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Services;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Tests.Ciclos;

/// <summary>Fase 3: planificar el ciclo de un lote, modificar su configuración, registrar la siembra y consultarlo.</summary>
public class CiclosTests
{
    private sealed class CatalogoFake(List<TipoCultivo> cultivos, List<VariedadCultivo> variedades) : ITipoCultivoRepositorio
    {
        public Task<TipoCultivo?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(cultivos.FirstOrDefault(c => c.Id == id));
        public Task<IReadOnlyList<TipoCultivo>> ListarAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<TipoCultivo>>(cultivos);
        public Task<IReadOnlyList<VariedadCultivo>> ListarVariedadesAsync(IReadOnlyCollection<int>? ids = null, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<VariedadCultivo>>(variedades);
        public Task<VariedadCultivo?> ObtenerVariedadPorIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(variedades.FirstOrDefault(v => v.Id == id));
    }

    /// <summary>Simula la base: asigna el Id al agregar (lo necesita la bitácora de la entidad nueva).</summary>
    private sealed class CiclosFake : ICicloProductivoRepositorio
    {
        public List<CicloProductivo> Ciclos { get; } = [];
        private int _siguienteId = 100;

        public Task<CicloProductivo?> ObtenerActivoDeLoteAsync(int loteId, CancellationToken ct = default) =>
            Task.FromResult(Ciclos.FirstOrDefault(c => c.LoteId == loteId && c.EstaActivo));

        public Task<IReadOnlyList<CicloProductivo>> ListarEnCursoAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<CicloProductivo>>(Ciclos.Where(c => c.Estado == EstadoCiclo.EnCurso).ToList());

        public Task AgregarAsync(CicloProductivo ciclo, CancellationToken ct = default)
        {
            ConId(ciclo, _siguienteId++);
            typeof(ConfiguracionCultivo).GetProperty(nameof(ConfiguracionCultivo.CicloId))!.SetValue(ciclo.Configuracion, ciclo.Id);
            Ciclos.Add(ciclo);
            return Task.CompletedTask;
        }
    }

    /// <summary>Temperaturas pasadas: un valor para el año en curso (desde 2026) y otro para los anteriores.</summary>
    private sealed class HistoricoFake : IServicioClimaHistorico
    {
        public decimal MediaActual { get; set; } = 18m;
        public decimal MediaAnteriores { get; set; } = 20m;
        public bool Caido { get; set; }
        public int Llamadas { get; private set; }
        public Task<IReadOnlyList<TemperaturaMediaDiaria>> ObtenerTemperaturasMediasAsync(Coordenada punto, DateOnly desde, DateOnly hasta, CancellationToken ct = default)
        {
            Llamadas++;
            if (Caido) throw new ServicioExternoNoDisponibleException("caída");
            var lista = new List<TemperaturaMediaDiaria>();
            for (var f = desde; f <= hasta; f = f.AddDays(1))
                lista.Add(new TemperaturaMediaDiaria(f, f.Year >= 2026 && f >= new DateOnly(2026, 6, 1) ? MediaActual : MediaAnteriores));
            return Task.FromResult<IReadOnlyList<TemperaturaMediaDiaria>>(lista);
        }
    }

    private const int Productor = 10;
    private const int Otro = 20;

    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new(); // 19/12/2026
    private readonly CiclosFake _ciclos = new();
    private readonly CatalogoFake _catalogo;
    private readonly Lote _lote;

    public CiclosTests()
    {
        var tomate = ConId(TipoCultivo.Crear("Tomate para industria", 120, 7, 150, 25, 1, TipoRiego.Goteo, 30, 1, null, null, 89_800,
            "Solanum lycopersicum", [9, 10, 11]), 1);
        var cebolla = ConId(TipoCultivo.Crear("Cebolla", 240, 20, 80, 10, 4, TipoRiego.Surco, null, null, 4, 85, 38_000,
            "Allium cepa", [2, 3, 4, 5]), 2);
        var hm1892 = ConId(VariedadCultivo.Crear(1, "HM 1892", "Harris Moran", 115, null, 91_400), 1);
        _catalogo = new CatalogoFake([tomate, cebolla], [hm1892]);

        var perimetro = Perimetro.Crear([(-31.5, -68.5), (-31.5, -68.49), (-31.51, -68.49), (-31.51, -68.5)]);
        _lote = Lote.Crear("Lote Norte", perimetro, 2m, Productor, Reloj.Inicio);
        _db.Lotes.Add(_lote);
        _db.SaveChangesAsync().Wait();
    }

    private static T ConId<T>(T entidad, int id) where T : BaseEntity
    {
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(entidad, id);
        return entidad;
    }

    private Task<CicloDto> Planificar(int usuario = Productor, string rol = NombresRol.Productor,
        int cultivo = 1, int? variedad = null, int mes = 10, TipoRiego? riego = null) =>
        new PlanificarCicloHandler(new LoteRepositorioFake(_db), _ciclos, _catalogo, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db)
            .Handle(new PlanificarCicloCommand(usuario, rol, _lote.Id, cultivo, variedad, ModalidadSiembra.Trasplante, mes, null, riego), default);

    private Task<CicloDto?> Obtener(int usuario = Productor, string rol = NombresRol.Productor) =>
        new ObtenerCicloActivoHandler(new LoteRepositorioFake(_db), _ciclos, _catalogo)
            .Handle(new ObtenerCicloActivoQuery(usuario, rol, _lote.Id), default);

    private Task<CicloDto> Modificar(int cultivo, ModalidadSiembra modalidad, int mes, MarcoDto marco, TipoRiego riego,
        int usuario = Productor, string rol = NombresRol.Productor) =>
        new ModificarConfiguracionHandler(new LoteRepositorioFake(_db), _ciclos, _catalogo, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db)
            .Handle(new ModificarConfiguracionCommand(usuario, rol, _lote.Id, cultivo, null, modalidad, mes, marco, riego), default);

    private readonly HistoricoFake _historico = new();

    private Task<EstimacionCosechaDto> Estimacion() =>
        new ObtenerEstimacionCosechaHandler(new LoteRepositorioFake(_db), _ciclos, _catalogo, _historico, _reloj)
            .Handle(new ObtenerEstimacionCosechaQuery(Productor, NombresRol.Productor, _lote.Id), default);

    private Task<CicloDto> Iniciar(DateOnly fecha) =>
        new IniciarCicloHandler(new LoteRepositorioFake(_db), _ciclos, _catalogo, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db)
            .Handle(new IniciarCicloCommand(Productor, NombresRol.Productor, _lote.Id, fecha), default);

    [Fact]
    public async Task Planificar_precarga_valores_calcula_insumos_y_registra_en_la_bitacora()
    {
        var ciclo = await Planificar(variedad: 1);

        Assert.Equal(EstadoCiclo.Planificado, ciclo.Estado);
        Assert.Equal("Tomate para industria", ciclo.Configuracion.Cultivo);
        Assert.Equal("HM 1892", ciclo.Configuracion.Variedad);
        Assert.Equal(150m, ciclo.Configuracion.DistanciaEntreSurcosCm);
        Assert.Equal(1, ciclo.Configuracion.LineasCintaPorBordo);
        // 2 ha: 6 667 m de bordo/ha, 26 667 plantas/ha, 13 333 m de cinta
        Assert.Equal(26_667m, ciclo.Insumos.PlantasPorHa);
        Assert.Equal(13_333m, ciclo.Insumos.MetrosCintaTotal);
        Assert.Equal("Cinta con goteros cada 30 cm", ciclo.RecomendacionCinta);
        Assert.Empty(ciclo.Advertencias);
        Assert.Equal(182_800m, ciclo.RendimientoProyectadoKg); // 91 400 × 2
        Assert.True(ciclo.PuedeEditar);
        Assert.Contains(_db.Auditoria, r => r.Accion == AccionAuditoria.CicloPlanificado && r.EntidadId == ciclo.Id);
    }

    [Fact]
    public async Task Mes_y_riego_distintos_de_los_recomendados_se_guardan_con_advertencias()
    {
        var ciclo = await Planificar(mes: 6, riego: TipoRiego.Surco);
        Assert.Equal(2, ciclo.Advertencias.Count);
        Assert.Equal(0, ciclo.Configuracion.LineasCintaPorBordo);
        Assert.Null(ciclo.Insumos.MetrosCintaTotal);
        Assert.NotNull(ciclo.Insumos.MetrosSurcoTotal);
    }

    [Fact]
    public async Task Segundo_ciclo_activo_en_el_lote_responde_conflicto()
    {
        await Planificar();
        await Assert.ThrowsAsync<ConflictoException>(() => Planificar());
    }

    [Fact]
    public async Task Sin_acceso_al_lote_responde_404_y_el_administrador_solo_lee()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Planificar(usuario: Otro));
        await Assert.ThrowsAsync<ProhibidoException>(() => Planificar(usuario: 30, rol: NombresRol.Administrador));

        await Planificar();
        var visto = await Obtener(30, NombresRol.Administrador);
        Assert.NotNull(visto);
        Assert.False(visto!.PuedeEditar);
    }

    [Fact]
    public async Task Cultivo_o_variedad_inexistentes_responden_404()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Planificar(cultivo: 77));
        await Assert.ThrowsAsync<NotFoundException>(() => Planificar(variedad: 77));
    }

    [Fact]
    public async Task Variedad_de_otro_cultivo_es_regla_de_dominio()
    {
        await Assert.ThrowsAsync<DomainRuleException>(() => Planificar(cultivo: 2, variedad: 1));
    }

    [Fact]
    public async Task Lote_sin_ciclo_devuelve_null()
    {
        Assert.Null(await Obtener());
    }

    [Fact]
    public async Task Modificar_cambia_el_cultivo_y_recalcula()
    {
        await Planificar();
        var ciclo = await Modificar(2, ModalidadSiembra.SiembraDirecta, 3, new MarcoDto(80, 10, 4, 0), TipoRiego.Surco);

        Assert.Equal("Cebolla", ciclo.Configuracion.Cultivo);
        Assert.Equal(76_000m, ciclo.RendimientoProyectadoKg);   // 38 000 × 2
        Assert.NotNull(ciclo.Insumos.KgSemillaTotal);           // la cebolla tiene PMS y PG
        Assert.Contains(_db.Auditoria, r => r.Accion == AccionAuditoria.ConfiguracionCultivoModificada);
    }

    [Fact]
    public async Task Modificar_la_densidad_recalcula_el_rendimiento_y_avisa_si_se_aleja_de_la_recomendada()
    {
        await Planificar();
        // Tomate con 2 hileras por bordo: el doble de plantas que el marco recomendado (150 / 25 / 1)
        var ciclo = await Modificar(1, ModalidadSiembra.Trasplante, 10, new MarcoDto(150, 25, 2, 1), TipoRiego.Goteo);

        Assert.Equal(179_600m, ciclo.RendimientoProyectadoKgHa);           // 89 800 × 2
        Assert.Equal(179_600m * 2, ciclo.RendimientoProyectadoKg);         // lote de 2 ha
        Assert.Contains(ciclo.Advertencias, a => a.Contains("100 % por encima"));
    }

    [Fact]
    public async Task Estimacion_sin_siembra_no_consulta_el_clima()
    {
        await Planificar();
        var e = await Estimacion();
        Assert.Equal("SinSiembra", e.Resultado);
        Assert.Null(e.FechaEstimada);
        Assert.Equal(0, _historico.Llamadas);
    }

    [Fact]
    public async Task Estimacion_corrige_la_fecha_si_hizo_mas_frio_que_lo_normal()
    {
        await Planificar();
        await Iniciar(new DateOnly(2026, 11, 1)); // tomate: 120 ± 7 días → 1/3/2027
        var e = await Estimacion();

        // 48 días (1/11 al 18/12) al 90 % de la normal → 4,8 → 5 días más tarde
        Assert.Equal("Ajustada", e.Resultado);
        Assert.Equal(new DateOnly(2027, 3, 1), e.FechaBase);
        Assert.Equal(5, e.AjusteDias);
        Assert.Equal(new DateOnly(2027, 3, 6), e.FechaEstimada);
        Assert.Equal(48, e.DiasConDatos);
        Assert.Contains("más frío", e.Mensaje);
        Assert.Contains("18 °C frente a 20 °C", e.Mensaje);
        Assert.Equal(2, _historico.Llamadas); // desde la siembra y los 10 años anteriores
    }

    [Fact]
    public async Task Estimacion_sin_api_de_clima_usa_el_ciclo_vegetativo_e_informa()
    {
        await Planificar();
        await Iniciar(new DateOnly(2026, 11, 1));
        _historico.Caido = true;
        var e = await Estimacion();

        Assert.Equal("SinClima", e.Resultado);
        Assert.Equal(new DateOnly(2027, 3, 1), e.FechaEstimada);
        Assert.Equal(7, e.VariacionDias);
        Assert.Contains("solo con el ciclo", e.Mensaje);
    }

    [Fact]
    public async Task Estimacion_con_siembra_de_hoy_no_tiene_dias_para_comparar()
    {
        await Planificar();
        await Iniciar(new DateOnly(2026, 12, 19));
        var e = await Estimacion();
        Assert.Equal("PocosDatos", e.Resultado);
        Assert.Equal(0, _historico.Llamadas);
    }

    [Fact]
    public void La_normal_de_cada_dia_pide_al_menos_5_anios()
    {
        var obs = new List<TemperaturaMediaDiaria> { new(new DateOnly(2026, 11, 1), 18m) };
        var pocos = Enumerable.Range(1, 4).Select(k => new TemperaturaMediaDiaria(new DateOnly(2026 - k, 11, 1), 20m)).ToList();
        Assert.Empty(ObtenerEstimacionCosechaHandler.Normales(obs, pocos));
        var cinco = Enumerable.Range(1, 5).Select(k => new TemperaturaMediaDiaria(new DateOnly(2026 - k, 11, 1), 20m + k)).ToList();
        Assert.Equal(23m, ObtenerEstimacionCosechaHandler.Normales(obs, cinco)[new DateOnly(2026, 11, 1)]);
    }

    [Fact]
    public async Task Modificar_sin_ciclo_responde_404()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            Modificar(1, ModalidadSiembra.Trasplante, 10, new MarcoDto(150, 25, 1, 1), TipoRiego.Goteo));
    }

    [Fact]
    public async Task Iniciar_pasa_a_en_curso_con_fecha_estimada_de_cosecha()
    {
        await Planificar();
        var ciclo = await Iniciar(new DateOnly(2026, 10, 15));

        Assert.Equal(EstadoCiclo.EnCurso, ciclo.Estado);
        Assert.Equal(new DateOnly(2027, 2, 12), ciclo.FechaEstimadaCosecha);
        Assert.Equal(7, ciclo.VariacionCosechaDias);
        Assert.Contains(_db.Auditoria, r => r.Accion == AccionAuditoria.CicloIniciado);
    }

    [Fact]
    public async Task Una_vez_en_curso_no_se_advierte_el_mes_de_inicio()
    {
        await Planificar(mes: 6);
        var ciclo = await Iniciar(new DateOnly(2026, 6, 10));
        Assert.Empty(ciclo.Advertencias);
    }

    [Fact]
    public async Task Consultar_usa_la_superficie_actual_del_lote()
    {
        await Planificar();
        _lote.ActualizarPerimetro(_lote.Perimetro, 4m, Reloj.Inicio);
        var ciclo = await Obtener();
        Assert.Equal(4m, ciclo!.SuperficieHectareas);
        Assert.Equal(359_200m, ciclo.RendimientoProyectadoKg); // 89 800 × 4
    }
}
