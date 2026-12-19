using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Domain.Tests.Entities;

public class TokenUsuarioTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Token_de_recuperacion_vence_a_los_30_minutos()
    {
        var t = TokenUsuario.Crear(1, TipoTokenUsuario.RecuperacionContrasena, "hash", Ahora);

        Assert.True(t.EsValido(Ahora.AddMinutes(29)));
        Assert.False(t.EsValido(Ahora.AddMinutes(30)));
    }

    [Fact]
    public void Token_de_activacion_vence_a_las_48_horas()
    {
        var t = TokenUsuario.Crear(1, TipoTokenUsuario.ActivacionCuenta, "hash", Ahora);
        Assert.Equal(Ahora.AddHours(48), t.ExpiraEn);
    }

    [Fact]
    public void Token_se_usa_una_sola_vez()
    {
        var t = TokenUsuario.Crear(1, TipoTokenUsuario.RecuperacionContrasena, "hash", Ahora);
        t.MarcarUsado(Ahora.AddMinutes(1));

        Assert.False(t.EsValido(Ahora.AddMinutes(2)));
        Assert.Throws<DomainRuleException>(() => t.MarcarUsado(Ahora.AddMinutes(2)));
    }

    [Fact]
    public void Invalidar_anula_un_token_pendiente_sin_fallar_si_ya_estaba_usado()
    {
        var t = TokenUsuario.Crear(1, TipoTokenUsuario.ActivacionCuenta, "hash", Ahora);

        t.Invalidar(Ahora.AddMinutes(1));
        t.Invalidar(Ahora.AddMinutes(2)); // segunda vez: no cambia nada ni lanza excepción

        Assert.False(t.EsValido(Ahora.AddMinutes(3)));
        Assert.Equal(Ahora.AddMinutes(1), t.UsadoEn);
    }

    [Fact]
    public void Token_expirado_no_se_puede_usar()
    {
        var t = TokenUsuario.Crear(1, TipoTokenUsuario.RecuperacionContrasena, "hash", Ahora);
        Assert.Throws<DomainRuleException>(() => t.MarcarUsado(Ahora.AddMinutes(31)));
    }
}
