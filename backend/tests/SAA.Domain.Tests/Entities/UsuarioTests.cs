using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.Entities;

public class UsuarioTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 19, 10, 0, 0, TimeSpan.Zero);
    private static readonly Email EmailPablo = Email.Crear("pablo@ejemplo.com");

    private static Usuario UsuarioActivo()
    {
        var u = Usuario.Crear("Pablo Vega", EmailPablo, "hash-bcrypt", rolId: 1, Ahora);
        u.ConfirmarEmail();
        return u;
    }

    [Fact]
    public void Crear_nace_sin_activar()
    {
        var u = Usuario.Crear("Pablo Vega", EmailPablo, "hash", 1, Ahora);

        Assert.Equal(EmailPablo, u.Email);
        Assert.False(u.EmailConfirmado);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Nombre_vacio_lanza_DomainRuleException(string nombre)
    {
        Assert.Throws<DomainRuleException>(() => Usuario.Crear(nombre, EmailPablo, "hash", 1, Ahora));
    }

    [Fact]
    public void Super_administrador_inicial_nace_activado()
    {
        var u = Usuario.CrearSuperAdministradorInicial("Admin", Email.Crear("admin@ejemplo.com"), "hash", 4, Ahora);
        Assert.True(u.EmailConfirmado);
    }

    [Fact]
    public void Inicio_exitoso_reinicia_intentos()
    {
        var u = UsuarioActivo();
        u.IntentarIniciarSesion(false, Ahora);
        u.IntentarIniciarSesion(false, Ahora);

        Assert.Equal(ResultadoInicioSesion.Exitoso, u.IntentarIniciarSesion(true, Ahora));
        Assert.Equal(0, u.IntentosFallidos);
    }

    [Fact]
    public void Cuatro_fallos_no_bloquean_y_el_quinto_bloquea_15_minutos()
    {
        var u = UsuarioActivo();
        for (var i = 0; i < 4; i++)
            Assert.Equal(ResultadoInicioSesion.CredencialesInvalidas, u.IntentarIniciarSesion(false, Ahora));

        Assert.False(u.EstaBloqueado(Ahora));
        Assert.Equal(ResultadoInicioSesion.CuentaBloqueada, u.IntentarIniciarSesion(false, Ahora));
        Assert.Equal(Ahora.AddMinutes(15), u.BloqueadoHasta);
    }

    [Fact]
    public void Bloqueada_rechaza_incluso_la_contrasena_correcta()
    {
        var u = UsuarioActivo();
        for (var i = 0; i < 5; i++) u.IntentarIniciarSesion(false, Ahora);

        Assert.Equal(ResultadoInicioSesion.CuentaBloqueada, u.IntentarIniciarSesion(true, Ahora.AddMinutes(5)));
        Assert.Equal(10, u.MinutosRestantesBloqueo(Ahora.AddMinutes(5)));
    }

    [Fact]
    public void Pasados_15_minutos_se_puede_volver_a_entrar()
    {
        var u = UsuarioActivo();
        for (var i = 0; i < 5; i++) u.IntentarIniciarSesion(false, Ahora);

        Assert.Equal(ResultadoInicioSesion.Exitoso, u.IntentarIniciarSesion(true, Ahora.AddMinutes(16)));
        Assert.Null(u.BloqueadoHasta);
    }

    [Fact]
    public void Cuenta_sin_activar_no_inicia_sesion_aunque_la_contrasena_sea_correcta()
    {
        var u = Usuario.Crear("Pablo", EmailPablo, "hash", 1, Ahora);

        Assert.Equal(ResultadoInicioSesion.CuentaNoActivada, u.IntentarIniciarSesion(true, Ahora));
        Assert.Equal(0, u.IntentosFallidos);
    }

    [Fact]
    public void Cambiar_contrasena_levanta_el_bloqueo()
    {
        var u = UsuarioActivo();
        for (var i = 0; i < 5; i++) u.IntentarIniciarSesion(false, Ahora);

        u.CambiarContrasena("nuevo-hash");

        Assert.False(u.EstaBloqueado(Ahora));
        Assert.Equal("nuevo-hash", u.HashContrasena);
    }
}
