using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Clima.Queries.ObtenerPronosticoLote;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Tests.Clima;

/// <summary>Fase 4: pronóstico de un lote con los riesgos del cultivo de su ciclo activo.</summary>
public class PronosticoLoteTests
{
    private sealed class PronosticoFake : IServicioPronostico
    {
        public bool Caido { get; set; }
        public Coordenada? PuntoPedido { get; private set; }
        public Task<PronosticoObtenido> ObtenerPronosticoAsync(Coordenada punto, int dias, CancellationToken ct = default)
        {
            if (Caido) throw new ServicioExternoNoDisponibleException("No hay servicio de pronóstico disponible en este momento.");
            PuntoPedido = punto;
            var hoy = new DateOnly(2026, 10, 1);
            return Task.FromResult(new PronosticoObtenido("Open-Meteo",
                [new PronosticoDiario(hoy, 2.5m, 20), new PronosticoDiario(hoy.AddDays(1), 8, 36), new PronosticoDiario(hoy.AddDays(2), 10, 25, 35, 20)]));
        }
    }

    private sealed class CatalogoFake(TipoCultivo cultivo) : ITipoCultivoRepositorio
    {
        public Task<TipoCultivo?> ObtenerPorIdAsync(int id, CancellationToken ct = default) => Task.FromResult(id == cultivo.Id ? cultivo : null);
        public Task<IReadOnlyList<TipoCultivo>> ListarAsync(CancellationToken ct = default) => Task.FromResult<IReadOnlyList<TipoCultivo>>([cultivo]);
        public Task<IReadOnlyList<VariedadCultivo>> ListarVariedadesAsync(IReadOnlyCollection<int>? ids = null, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<VariedadCultivo>>([]);
        public Task<VariedadCultivo?> ObtenerVariedadPorIdAsync(int id, CancellationToken ct = default) => Task.FromResult<VariedadCultivo?>(null);
    }

    private sealed class CiclosFake : ICicloProductivoRepositorio
    {
        public CicloProductivo? Activo { get; set; }
        public Task<CicloProductivo?> ObtenerActivoDeLoteAsync(int loteId, CancellationToken ct = default) =>
            Task.FromResult(Activo?.LoteId == loteId ? Activo : null);
        public Task<IReadOnlyList<CicloProductivo>> ListarEnCursoAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<CicloProductivo>>(Activo is null ? [] : [Activo]);
        public Task AgregarAsync(CicloProductivo ciclo, CancellationToken ct = default) => Task.CompletedTask;
    }

    private const int Productor = 10;
    private readonly BaseEnMemoria _db = new();
    private readonly PronosticoFake _pronostico = new();
    private readonly CiclosFake _ciclos = new();
    private readonly TipoCultivo _tomate;
    private readonly Lote _lote;

    public PronosticoLoteTests()
    {
        _tomate = TipoCultivo.Crear("Tomate para industria", 120, 7, 150, 25, 1, TipoRiego.Goteo, 30, 1, null, null, 89_800);
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(_tomate, 1);
        _tomate.DefinirSensibilidadClimatica(3m, 35m);

        _lote = Lote.Crear("Lote Norte", Perimetro.Crear([(-31.50, -68.50), (-31.50, -68.48), (-31.52, -68.48), (-31.52, -68.50)]), 2m, Productor, Reloj.Inicio);
        _db.Lotes.Add(_lote);
        _db.SaveChangesAsync().Wait();
    }

    private Task<PronosticoLoteDto> Consultar(int usuario = Productor, string rol = NombresRol.Productor) =>
        new ObtenerPronosticoLoteHandler(new LoteRepositorioFake(_db), _ciclos, new CatalogoFake(_tomate), _pronostico)
            .Handle(new ObtenerPronosticoLoteQuery(usuario, rol, _lote.Id), default);

    [Fact]
    public async Task Sin_ciclo_evalua_solo_lluvia_y_viento()
    {
        var r = await Consultar();
        Assert.Equal("Open-Meteo", r.Proveedor);
        Assert.Equal(3, r.Dias.Count);
        Assert.Equal(35m, r.Dias[2].PrecipitacionMm);
        Assert.Null(r.Cultivo);
        Assert.Equal(TipoEventoClimatico.LluviaIntensa, Assert.Single(r.Riesgos).Evento);
        Assert.Equal(30m, r.UmbralLluviaMm);
        Assert.Equal(60m, r.UmbralVientoKmh);
        Assert.True(Math.Abs(_pronostico.PuntoPedido!.Latitud - -31.51) < 1e-9); // centro del lote
    }

    [Fact]
    public async Task Con_ciclo_evalua_los_umbrales_del_cultivo()
    {
        _ciclos.Activo = CicloProductivo.Planificar(_lote, _tomate, null, ModalidadSiembra.Trasplante, 10, null, null, Productor, Reloj.Inicio);
        var r = await Consultar();
        Assert.Equal("Tomate para industria", r.Cultivo);
        Assert.Equal(3, r.Riesgos.Count);
        Assert.Equal(TipoEventoClimatico.Helada, r.Riesgos[0].Evento);
        Assert.Equal(TipoEventoClimatico.CalorExtremo, r.Riesgos[1].Evento);
        Assert.Equal(TipoEventoClimatico.LluviaIntensa, r.Riesgos[2].Evento);
    }

    [Fact]
    public async Task Sin_acceso_al_lote_responde_404()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Consultar(usuario: 99));
    }

    [Fact]
    public async Task Sin_proveedor_disponible_responde_503()
    {
        _pronostico.Caido = true;
        await Assert.ThrowsAsync<ServicioExternoNoDisponibleException>(() => Consultar());
    }
}
