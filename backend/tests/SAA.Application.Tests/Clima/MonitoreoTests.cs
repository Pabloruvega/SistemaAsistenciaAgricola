using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Clima.Commands.MonitorearClima;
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

        public Task<PronosticoObtenido> ObtenerPronosticoAsync(Coordenada punto, int dias, CancellationToken ct = default)
        {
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
            _alertas, _preferencias, _pronostico, _notificador, _reloj, _db).Handle(new MonitorearClimaCommand(), default);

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
}
