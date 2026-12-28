using SAA.Application.Features.Clima.Commands.ActualizarMisPreferencias;
using SAA.Application.Features.Clima.Queries.ObtenerMisPreferencias;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Entities;
using SAA.Domain.Enums;

namespace SAA.Application.Tests.Clima;

/// <summary>Fase 4: preferencias de alertas por tipo y canal (HU-13).</summary>
public class PreferenciasTests
{
    private readonly BaseEnMemoria _db = new();
    private readonly PreferenciasFake _preferencias = new();
    private readonly Reloj _reloj = new();

    private Task<IReadOnlyList<Features.Clima.Common.PreferenciaAlertaDto>> Obtener(int usuario = 10) =>
        new ObtenerMisPreferenciasHandler(_preferencias).Handle(new ObtenerMisPreferenciasQuery(usuario), default);

    private Task<IReadOnlyList<Features.Clima.Common.PreferenciaAlertaDto>> Actualizar(params CambioPreferencia[] cambios) =>
        new ActualizarMisPreferenciasHandler(_preferencias, _reloj, _db).Handle(new ActualizarMisPreferenciasCommand(10, cambios), default);

    [Fact]
    public async Task Sin_configurar_todo_esta_activado()
    {
        var lista = await Obtener();
        Assert.Equal(Enum.GetValues<TipoEventoClimatico>().Length, lista.Count);
        Assert.True(lista.All(p => p.Email && p.Push));
        Assert.Contains(lista, p => p.Titulo == "Lluvia intensa");
    }

    [Fact]
    public async Task Guarda_solo_los_tipos_enviados_y_devuelve_todos()
    {
        var lista = await Actualizar(new CambioPreferencia(TipoEventoClimatico.VientoFuerte, false, true));
        Assert.Single(_preferencias.Guardadas);
        var viento = lista.Single(p => p.Evento == TipoEventoClimatico.VientoFuerte);
        Assert.False(viento.Email);
        Assert.True(viento.Push);
        Assert.True(lista.Where(p => p.Evento != TipoEventoClimatico.VientoFuerte).All(p => p.Email));
    }

    [Fact]
    public async Task Modifica_la_preferencia_existente_sin_duplicarla()
    {
        await Actualizar(new CambioPreferencia(TipoEventoClimatico.Helada, false, false));
        await Actualizar(new CambioPreferencia(TipoEventoClimatico.Helada, true, false));
        var helada = Assert.Single(_preferencias.Guardadas);
        Assert.True(helada.Email);
        Assert.False(helada.Push);
    }

    [Fact]
    public async Task Las_preferencias_son_de_cada_usuario()
    {
        await Actualizar(new CambioPreferencia(TipoEventoClimatico.Helada, false, false));
        Assert.True((await Obtener(usuario: 20)).All(p => p.Email));
    }

    [Fact]
    public void El_validador_rechaza_repetidos_y_listas_vacias()
    {
        var v = new ActualizarMisPreferenciasCommandValidator();
        Assert.False(v.Validate(new ActualizarMisPreferenciasCommand(10, [])).IsValid);
        Assert.False(v.Validate(new ActualizarMisPreferenciasCommand(10,
            [new(TipoEventoClimatico.Helada, true, true), new(TipoEventoClimatico.Helada, false, true)])).IsValid);
        Assert.True(v.Validate(new ActualizarMisPreferenciasCommand(10, [new(TipoEventoClimatico.Helada, true, true)])).IsValid);
    }
}
