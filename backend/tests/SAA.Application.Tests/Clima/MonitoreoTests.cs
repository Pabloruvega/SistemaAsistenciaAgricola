using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Clima.Commands.MonitorearClima;
using SAA.Application.Features.Clima.Common;
using SAA.Application.Features.Clima.Queries.ListarAlertasLote;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Tests.Clima;

/// <summary>Fase 4: monitoreo periódico, alertas sin repetir y aviso por email.</summary>
public class MonitoreoTests
{
    private sealed class PronosticoFake : IServicioPronostico
    {
        public HashSet<int> LotesCaidos { get; } = [];
        public Func<DateOnly, IReadOnlyList<PronosticoDiario>> Dias { get; set; } = hoy =>
            [new PronosticoDiario(hoy, 1.5m, 22), new PronosticoDiario(hoy.AddDays(1), 10, 37, 0, 30)];
        public Dictionary<(double, double), int> PorPunto { get; } = [];
        public bool TodoCaido { get; set; }
        public int Llamadas { get; private set; }

        public Task<PronosticoObtenido> ObtenerPronosticoAsync(Coordenada punto, int dias, CancellationToken ct = default)
        {
            Llamadas++;
            if (TodoCaido)
                throw new ServicioExternoNoDisponibleException("No hay servicio de pronóstico disponible en este momento.");
            if (PorPunto.TryGetValue((punto.Latitud, punto.Longitud), out var lote) && LotesCaidos.Contains(lote))
                throw new ServicioExternoNoDisponibleException("No hay servicio de pronóstico disponible en este momento.");
            return Task.FromResult(new PronosticoObtenido("Open-Meteo", Dias(new DateOnly(2026, 12, 19))));
        }
    }

    private sealed class NotificadorFake : INotificadorAlertas
    {
        public bool Falla { get; set; }
        public List<(string Para, AvisoAlertas Aviso)> Enviados { get; } = [];
        public Task<bool> EnviarEmailAsync(Email destino, string nombre, AvisoAlertas aviso, CancellationToken ct = default)
        {
            if (Falla) return Task.FromResult(false);
            Enviados.Add((destino.Value, aviso));
            return Task.FromResult(true);
        }

        public bool FallaAvisoServicio { get; set; }
        public List<(string Para, AvisoServicioClima Aviso)> AvisosServicio { get; } = [];
        public Task<bool> EnviarAvisoServicioAsync(Email destino, string nombre, AvisoServicioClima aviso, CancellationToken ct = default)
        {
            if (FallaAvisoServicio) return Task.FromResult(false);
            AvisosServicio.Add((destino.Value, aviso));
            return Task.FromResult(true);
        }
    }

    private sealed class AlertasFake : IAlertaClimaticaRepositorio
    {
        public List<AlertaClimatica> Alertas { get; } = [];
        private int _id = 500;
        public Task<bool> ExisteAsync(int cicloId, TipoEventoClimatico evento, DateOnly fecha, CancellationToken ct = default) =>
            Task.FromResult(Alertas.Any(a => a.CicloId == cicloId && a.Evento == evento && a.FechaEvento == fecha));
        public Task<IReadOnlyList<AlertaClimatica>> ListarDeLoteAsync(int loteId, int limite, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<AlertaClimatica>>(Alertas.Where(a => a.LoteId == loteId).OrderByDescending(a => a.DetectadaEn).Take(limite).ToList());
        public Task AgregarAsync(AlertaClimatica alerta, CancellationToken ct = default)
        {
            typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(alerta, _id++);
            Alertas.Add(alerta);
            return Task.CompletedTask;
        }
    }

    private sealed class CiclosFake : ICicloProductivoRepositorio
    {
        public List<CicloProductivo> Ciclos { get; } = [];
        public Task<CicloProductivo?> ObtenerActivoDeLoteAsync(int loteId, CancellationToken ct = default) =>
            Task.FromResult(Ciclos.FirstOrDefault(c => c.LoteId == loteId && c.EstaActivo));
        public Task<IReadOnlyList<CicloProductivo>> ListarEnCursoAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<CicloProductivo>>(Ciclos.Where(c => c.Estado == EstadoCiclo.EnCurso).ToList());
        public Task AgregarAsync(CicloProductivo ciclo, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class CatalogoFake(TipoCultivo cultivo) : ITipoCultivoRepositorio
    {
        public Task<TipoCultivo?> ObtenerPorIdAsync(int id, CancellationToken ct = default) => Task.FromResult(id == cultivo.Id ? cultivo : null);
        public Task<IReadOnlyList<TipoCultivo>> ListarAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyList<TipoCultivo>>([cultivo]);
        public Task<IReadOnlyList<VariedadCultivo>> ListarVariedadesAsync(IReadOnlyCollection<int>? ids = null, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<VariedadCultivo>>([]);
        public Task<VariedadCultivo?> ObtenerVariedadPorIdAsync(int id, CancellationToken ct = default) => Task.FromResult<VariedadCultivo?>(null);
    }

    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new();
    private readonly PronosticoFake _pronostico = new();
    private readonly NotificadorFake _notificador = new();
    private readonly AlertasFake _alertas = new();
    private readonly CiclosFake _ciclos = new();
    private readonly PreferenciasFake _preferencias = new();
    private readonly SeguimientoServicioClima _seguimiento = new();
    private readonly TipoCultivo _tomate;
    private readonly Usuario _productor;

    public MonitoreoTests()
    {
        _tomate = TipoCultivo.Crear("Tomate para industria", 120, 7, 150, 25, 1, TipoRiego.Goteo, 30, 1, null, null, 89_800);
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(_tomate, 1);
        _tomate.DefinirSensibilidadClimatica(3m, 35m);
        _productor = _db.AgregarUsuarioActivo("productor@test.com", "hash");
    }

    /// <summary>Lote del productor con un ciclo de tomate; en curso salvo que se pida planificado.</summary>
    private Lote LoteConCiclo(double lat, bool enCurso = true)
    {
        var lote = Lote.Crear($"Lote {lat}", Perimetro.Crear([(lat, -68.50), (lat, -68.48), (lat - 0.02, -68.48), (lat - 0.02, -68.50)]), 2m, _productor.Id, Reloj.Inicio);
        _db.Lotes.Add(lote);
        _db.SaveChangesAsync().Wait();
        var ciclo = CicloProductivo.Planificar(lote, _tomate, null, ModalidadSiembra.Trasplante, 10, null, null, _productor.Id, Reloj.Inicio);
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(ciclo, 100 + _ciclos.Ciclos.Count);
        if (enCurso) ciclo.Iniciar(new DateOnly(2026, 10, 15), lote, _tomate, null, Reloj.Inicio);
        _ciclos.Ciclos.Add(ciclo);
        var c = lote.Perimetro.Centro();
        _pronostico.PorPunto[(c.Latitud, c.Longitud)] = lote.Id;
        return lote;
    }

    private Task<ResultadoMonitoreo> Monitorear() =>
        new MonitorearClimaHandler(_ciclos, new LoteRepositorioFake(_db), new CatalogoFake(_tomate), new UsuarioRepositorioFake(_db),
            _alertas, _preferencias, _pronostico, _notificador, _reloj, _db, _seguimiento).Handle(new MonitorearClimaCommand(), default);

    [Fact]
    public async Task Crea_alertas_con_accion_y_snapshot_y_avisa_por_email()
    {
        var lote = LoteConCiclo(-31.50);
        var r = await Monitorear();

        Assert.Equal(1, r.CiclosRevisados);
        Assert.Equal(2, r.AlertasNuevas); // helada (1,5 °C) y calor (37 °C); el viento de 30 km/h no llega a 60
        Assert.Empty(r.LotesSinPronostico);
        var eventos = _alertas.Alertas.Select(a => a.Evento).ToList();
        Assert.Contains(TipoEventoClimatico.Helada, eventos);
        Assert.Contains(TipoEventoClimatico.CalorExtremo, eventos);
        var helada = _alertas.Alertas.Single(a => a.Evento == TipoEventoClimatico.Helada);
        Assert.Equal(lote.Id, helada.LoteId);
        Assert.Contains("manta térmica", helada.AccionRecomendada);
        Assert.Contains("\"minimaC\":1.5", helada.SnapshotMeteorologico);
        Assert.Equal("Open-Meteo", helada.Proveedor);

        var (para, aviso) = Assert.Single(_notificador.Enviados); // un solo correo por lote
        Assert.Equal("productor@test.com", para);
        Assert.Equal(r.AlertasNuevas, aviso.Alertas.Count);
        Assert.True(_alertas.Alertas.All(a => a.EmailEnviadoEn is not null));
    }

    [Fact]
    public async Task No_repite_alertas_en_la_vuelta_siguiente()
    {
        LoteConCiclo(-31.50);
        var primera = await Monitorear();
        var segunda = await Monitorear();
        Assert.True(primera.AlertasNuevas > 0);
        Assert.Equal(0, segunda.AlertasNuevas);
        Assert.Single(_notificador.Enviados);
    }

    [Fact]
    public async Task Solo_revisa_ciclos_en_curso()
    {
        LoteConCiclo(-31.50, enCurso: false);
        var r = await Monitorear();
        Assert.Equal(0, r.CiclosRevisados);
        Assert.Empty(_alertas.Alertas);
    }

    [Fact]
    public async Task Un_lote_sin_pronostico_no_frena_a_los_demas()
    {
        var caido = LoteConCiclo(-31.50);
        LoteConCiclo(-32.50);
        _pronostico.LotesCaidos.Add(caido.Id);

        var r = await Monitorear();
        Assert.Equal(2, r.CiclosRevisados);
        Assert.Equal(caido.Id, Assert.Single(r.LotesSinPronostico));
        Assert.True(r.AlertasNuevas > 0);
    }

    [Fact]
    public async Task Si_el_correo_falla_la_alerta_queda_registrada_sin_marca_de_envio()
    {
        LoteConCiclo(-31.50);
        _notificador.Falla = true;
        var r = await Monitorear();
        Assert.True(r.AlertasNuevas > 0);
        Assert.Equal(0, r.EmailsEnviados);
        Assert.True(_alertas.Alertas.All(a => a.EmailEnviadoEn is null));
    }

    [Fact]
    public async Task Respeta_las_preferencias_de_email_del_usuario()
    {
        LoteConCiclo(-31.50);
        _preferencias.Guardadas.Add(PreferenciaAlerta.Crear(_productor.Id, TipoEventoClimatico.Helada, email: false, push: true, Reloj.Inicio));

        var r = await Monitorear();
        Assert.Equal(2, r.AlertasNuevas);                       // la alerta de helada igual queda registrada
        var (_, aviso) = Assert.Single(_notificador.Enviados);
        Assert.Equal(TipoEventoClimatico.CalorExtremo, Assert.Single(aviso.Alertas).Evento); // el correo solo trae el calor
        Assert.Null(_alertas.Alertas.Single(a => a.Evento == TipoEventoClimatico.Helada).EmailEnviadoEn);
        Assert.NotNull(_alertas.Alertas.Single(a => a.Evento == TipoEventoClimatico.CalorExtremo).EmailEnviadoEn);
    }

    [Fact]
    public async Task Con_todos_los_tipos_apagados_no_recibe_correos()
    {
        LoteConCiclo(-31.50);
        foreach (var e in Enum.GetValues<TipoEventoClimatico>())
            _preferencias.Guardadas.Add(PreferenciaAlerta.Crear(_productor.Id, e, email: false, push: false, Reloj.Inicio));

        var r = await Monitorear();
        Assert.True(r.AlertasNuevas > 0);
        Assert.Empty(_notificador.Enviados);
    }

    [Fact]
    public async Task Sin_riesgos_no_crea_alertas_ni_envia_correos()
    {
        LoteConCiclo(-31.50);
        _pronostico.Dias = hoy => [new PronosticoDiario(hoy, 12, 28, 0, 20)];
        var r = await Monitorear();
        Assert.Equal(0, r.AlertasNuevas);
        Assert.Empty(_notificador.Enviados);
    }

    [Fact]
    public async Task Lista_las_alertas_del_lote_y_respeta_los_permisos()
    {
        var lote = LoteConCiclo(-31.50);
        await Monitorear();

        var lista = await new ListarAlertasLoteHandler(new LoteRepositorioFake(_db), _alertas)
            .Handle(new ListarAlertasLoteQuery(_productor.Id, NombresRol.Productor, lote.Id), default);
        Assert.Equal(_alertas.Alertas.Count, lista.Count);
        Assert.Contains(lista, a => a.Titulo == "Helada" && a.Unidad == "°C");

        await Assert.ThrowsAsync<NotFoundException>(() => new ListarAlertasLoteHandler(new LoteRepositorioFake(_db), _alertas)
            .Handle(new ListarAlertasLoteQuery(999, NombresRol.Productor, lote.Id), default));
    }

    // ---------- RNF20 / C01: caída del servicio de pronóstico ----------

    private Usuario SuperAdmin()
    {
        var sa = _db.AgregarUsuarioActivo("sa@test.com", "hash", NombresRol.SuperAdministrador);
        _db.SaveChangesAsync().Wait();
        return sa;
    }

    [Fact]
    public async Task Si_ningun_lote_tiene_pronostico_el_servicio_queda_caido_sin_avisar_todavia()
    {
        SuperAdmin();
        LoteConCiclo(-31.50);
        _pronostico.TodoCaido = true;

        var r = await Monitorear();

        Assert.True(r.ServicioDisponible is false);
        Assert.False(r.AvisoAdministradorEnviado);
        Assert.Empty(_notificador.AvisosServicio);
        Assert.False(_seguimiento.Estado.Disponible);
        Assert.Equal(Reloj.Inicio, _seguimiento.Estado.CaidoDesde);
    }

    [Fact]
    public async Task Tras_tres_lotes_seguidos_sin_respuesta_corta_la_vuelta()
    {
        for (var i = 0; i < 5; i++) LoteConCiclo(-31.50 - i * 0.1);
        _pronostico.TodoCaido = true;

        var r = await Monitorear();

        Assert.Equal(MonitorearClimaHandler.FallasParaCortar, _pronostico.Llamadas);
        Assert.Equal(5, r.LotesSinPronostico.Count);
    }

    [Fact]
    public async Task Una_falla_parcial_no_cuenta_como_caida()
    {
        var caido = LoteConCiclo(-31.50);
        LoteConCiclo(-31.60);
        _pronostico.LotesCaidos.Add(caido.Id);

        var r = await Monitorear();

        Assert.True(r.ServicioDisponible is true);
        Assert.True(_seguimiento.Estado.Disponible);
        Assert.Equal([caido.Id], r.LotesSinPronostico);
    }

    [Fact]
    public async Task Avisa_una_vez_al_super_administrador_a_los_30_minutos_y_otra_cuando_vuelve()
    {
        SuperAdmin();
        LoteConCiclo(-31.50);
        _pronostico.TodoCaido = true;

        await Monitorear();                                  // 10:00, empieza la caída
        _reloj.Adelantar(TimeSpan.FromMinutes(25));
        Assert.False((await Monitorear()).AvisoAdministradorEnviado);   // 10:25, todavía no
        _reloj.Adelantar(TimeSpan.FromMinutes(5));
        Assert.True((await Monitorear()).AvisoAdministradorEnviado);    // 10:30, se avisa
        _reloj.Adelantar(TimeSpan.FromMinutes(5));
        Assert.False((await Monitorear()).AvisoAdministradorEnviado);   // 10:35, no se repite

        var (para, caida) = Assert.Single(_notificador.AvisosServicio);
        Assert.Equal("sa@test.com", para);
        Assert.False(caida.Recuperado);
        Assert.Equal(Reloj.Inicio, caida.CaidoDesde);
        Assert.Equal(1, caida.LotesSinPronostico);

        _pronostico.TodoCaido = false;
        _reloj.Adelantar(TimeSpan.FromMinutes(5));
        var r = await Monitorear();                          // 10:40, vuelve

        Assert.True(r.ServicioDisponible is true);
        Assert.True(_seguimiento.Estado.Disponible);
        Assert.Equal(2, _notificador.AvisosServicio.Count);
        var vuelta = _notificador.AvisosServicio[1].Aviso;
        Assert.True(vuelta.Recuperado);
        Assert.Equal(Reloj.Inicio, vuelta.CaidoDesde);
        Assert.True(_notificador.AvisosServicio.All(a => a.Para == "sa@test.com"));
    }

    [Fact]
    public async Task Si_el_aviso_no_sale_se_reintenta_en_la_vuelta_siguiente()
    {
        SuperAdmin();
        LoteConCiclo(-31.50);
        _pronostico.TodoCaido = true;
        _notificador.FallaAvisoServicio = true;

        await Monitorear();
        _reloj.Adelantar(TimeSpan.FromMinutes(30));
        Assert.False((await Monitorear()).AvisoAdministradorEnviado);

        _notificador.FallaAvisoServicio = false;
        _reloj.Adelantar(TimeSpan.FromMinutes(5));
        Assert.True((await Monitorear()).AvisoAdministradorEnviado);
        Assert.Single(_notificador.AvisosServicio);
    }

    [Fact]
    public async Task Si_no_se_habia_avisado_la_recuperacion_no_manda_correo()
    {
        SuperAdmin();
        LoteConCiclo(-31.50);
        _pronostico.TodoCaido = true;
        await Monitorear();

        _pronostico.TodoCaido = false;
        _reloj.Adelantar(TimeSpan.FromMinutes(10));
        await Monitorear();

        Assert.Empty(_notificador.AvisosServicio);
        Assert.True(_seguimiento.Estado.Disponible);
    }

    [Fact]
    public async Task Sin_ciclos_en_curso_no_cambia_el_estado()
    {
        var r = await Monitorear();
        Assert.Null(r.ServicioDisponible);
        Assert.Null(_seguimiento.Estado.UltimaVerificacion);
    }
}
