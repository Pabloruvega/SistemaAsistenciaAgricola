using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Domain.Tests.Entities;

public class PreferenciaAlertaTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Sin_preferencia_guardada_recibe_por_todos_los_canales()
    {
        Assert.True(PreferenciaAlerta.RecibeEmail([], TipoEventoClimatico.Helada));
        Assert.True(PreferenciaAlerta.RecibePush([], TipoEventoClimatico.Helada));
    }

    [Fact]
    public void Con_preferencia_guardada_usa_la_del_evento()
    {
        var prefs = new[] { PreferenciaAlerta.Crear(1, TipoEventoClimatico.Helada, email: false, push: true, Ahora) };
        Assert.False(PreferenciaAlerta.RecibeEmail(prefs, TipoEventoClimatico.Helada));
        Assert.True(PreferenciaAlerta.RecibePush(prefs, TipoEventoClimatico.Helada));
        Assert.True(PreferenciaAlerta.RecibeEmail(prefs, TipoEventoClimatico.CalorExtremo)); // otro evento: por defecto
    }

    [Fact]
    public void Cambiar_actualiza_la_fecha_solo_si_hay_cambios()
    {
        var p = PreferenciaAlerta.Crear(1, TipoEventoClimatico.Helada, true, true, Ahora);
        p.Cambiar(true, true, Ahora.AddDays(1));
        Assert.Equal(Ahora, p.ActualizadaEn);
        p.Cambiar(false, true, Ahora.AddDays(2));
        Assert.Equal(Ahora.AddDays(2), p.ActualizadaEn);
        Assert.False(p.Email);
    }

    [Fact]
    public void Sin_usuario_o_con_evento_invalido_lanza()
    {
        Assert.Throws<DomainRuleException>(() => PreferenciaAlerta.Crear(0, TipoEventoClimatico.Helada, true, true, Ahora));
        Assert.Throws<DomainRuleException>(() => PreferenciaAlerta.Crear(1, (TipoEventoClimatico)99, true, true, Ahora));
    }
}
