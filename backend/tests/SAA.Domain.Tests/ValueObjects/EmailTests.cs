using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.ValueObjects;

public class EmailTests
{
    [Fact]
    public void Normaliza_espacios_y_mayusculas()
    {
        Assert.Equal("pablo@ejemplo.com", Email.Crear("  Pablo@Ejemplo.com ").Value);
    }

    [Fact]
    public void Dos_emails_con_el_mismo_valor_son_iguales()
    {
        Assert.Equal(Email.Crear("pablo@ejemplo.com"), Email.Crear("PABLO@ejemplo.com"));
    }

    [Fact]
    public void Acepta_punto_en_el_usuario_y_dominios_compuestos()
    {
        Assert.Equal("pablo.vega@ejemplo.com.ar", Email.Crear("pablo.vega@ejemplo.com.ar").Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("sin-arroba")]
    [InlineData("pablo@")]
    [InlineData("pablo@ejemplo")]
    [InlineData("pablo.vega@ejemplo")]
    public void Email_invalido_lanza_DomainRuleException(string email)
    {
        Assert.Throws<DomainRuleException>(() => Email.Crear(email));
    }
}
