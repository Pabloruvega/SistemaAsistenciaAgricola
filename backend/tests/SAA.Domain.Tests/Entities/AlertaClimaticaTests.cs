using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Services;

namespace SAA.Domain.Tests.Entities;

public class AlertaClimaticaTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 27, 3, 0, 0, TimeSpan.Zero);
    private static readonly RiesgoClimatico Helada = new(TipoEventoClimatico.Helada, new DateOnly(2026, 12, 28), 1.5m, 3m);

    [Fact]
    public void Crear_copia_el_riesgo_y_agrega_la_accion_recomendada()
    {
        var a = AlertaClimatica.Crear(5, 100, Helada, "Open-Meteo", "{\"minimaC\":1.5}", Ahora);
        Assert.Equal(TipoEventoClimatico.Helada, a.Evento);
        Assert.Equal(new DateOnly(2026, 12, 28), a.FechaEvento);
        Assert.Equal(1.5m, a.ValorPronosticado);
        Assert.Equal(3m, a.Umbral);
        Assert.Equal(AccionesRecomendadas.Para(TipoEventoClimatico.Helada), a.AccionRecomendada);
        Assert.Null(a.EmailEnviadoEn);
        Assert.Null(a.PushEnviadoEn);
    }

    [Fact]
    public void Marcar_el_email_guarda_solo_el_primer_envio()
    {
        var a = AlertaClimatica.Crear(5, 100, Helada, "Open-Meteo", "{}", Ahora);
        a.MarcarEmailEnviado(Ahora.AddMinutes(1));
        a.MarcarEmailEnviado(Ahora.AddMinutes(30));
        Assert.Equal(Ahora.AddMinutes(1), a.EmailEnviadoEn);
    }

    [Fact]
    public void Sin_lote_ciclo_o_proveedor_lanza()
    {
        Assert.Throws<DomainRuleException>(() => AlertaClimatica.Crear(0, 100, Helada, "Open-Meteo", "{}", Ahora));
        Assert.Throws<DomainRuleException>(() => AlertaClimatica.Crear(5, 0, Helada, "Open-Meteo", "{}", Ahora));
        Assert.Throws<DomainRuleException>(() => AlertaClimatica.Crear(5, 100, Helada, " ", "{}", Ahora));
    }

    [Fact]
    public void Cada_evento_tiene_su_accion()
    {
        var textos = Enum.GetValues<TipoEventoClimatico>().Select(AccionesRecomendadas.Para).ToList();
        Assert.Equal(textos.Count, textos.Distinct().Count());
    }
}
