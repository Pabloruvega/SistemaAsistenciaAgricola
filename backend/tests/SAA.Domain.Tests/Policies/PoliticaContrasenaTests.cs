using SAA.Domain.Policies;

namespace SAA.Domain.Tests.Policies;

public class PoliticaContrasenaTests
{
    [Theory]
    [InlineData("corta1", 1)]          // menos de 8
    [InlineData("soloLetras", 1)]      // sin número
    [InlineData("12345678", 1)]        // sin letra
    [InlineData("", 3)]                // corta, sin letra, sin número
    public void Contrasena_invalida_informa_cada_requisito(string contrasena, int erroresEsperados)
    {
        Assert.Equal(erroresEsperados, PoliticaContrasena.Validar(contrasena).Count);
    }

    [Fact]
    public void Contrasena_valida_no_tiene_errores()
    {
        Assert.Empty(PoliticaContrasena.Validar("campo2026"));
    }
}
