using SAA.Application.Common.Exceptions;
using SAA.Application.Features.Usuarios.Commands.IniciarSesion;
using SAA.Application.Tests.Fakes;

namespace SAA.Application.Tests.Usuarios;

public class IniciarSesionHandlerTests
{
    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new();
    private readonly HasherFake _hasher = new();

    private IniciarSesionHandler CrearHandler() =>
        new(new UsuarioRepositorioFake(_db), _hasher, new TokenServiceFake(), new RegistroAuditoriaRepositorioFake(_db), _reloj, _db);

    [Fact]
    public async Task Credenciales_correctas_devuelven_token_y_datos_del_usuario()
    {
        _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));

        var respuesta = await CrearHandler().Handle(new("pablo@ejemplo.com", "Campo2026"), default);

        Assert.Equal("jwt-1-Productor", respuesta.Token);
        Assert.Equal("pablo@ejemplo.com", respuesta.Usuario.Email);
        Assert.Equal("Productor", respuesta.Usuario.Rol);
    }

    [Fact]
    public async Task Correo_inexistente_y_contrasena_incorrecta_dan_el_mismo_mensaje()
    {
        _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));

        var inexistente = await Assert.ThrowsAsync<NoAutorizadoException>(() =>
            CrearHandler().Handle(new("nadie@ejemplo.com", "Campo2026"), default));
        var incorrecta = await Assert.ThrowsAsync<NoAutorizadoException>(() =>
            CrearHandler().Handle(new("pablo@ejemplo.com", "Otra2026"), default));

        Assert.Equal(inexistente.Message, incorrecta.Message); // no revela qué dato falló (RF02)
    }

    [Fact]
    public async Task Correo_mal_escrito_se_trata_como_inexistente()
    {
        var ex = await Assert.ThrowsAsync<NoAutorizadoException>(() =>
            CrearHandler().Handle(new("esto-no-es-un-correo", "Campo2026"), default));
        Assert.Equal(IniciarSesionHandler.MensajeCredencialesInvalidas, ex.Message);
    }

    [Fact]
    public async Task Cinco_fallos_bloquean_y_el_bloqueo_persiste_aunque_la_contrasena_sea_correcta()
    {
        var usuario = _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));

        for (var i = 0; i < 5; i++)
            await Assert.ThrowsAsync<NoAutorizadoException>(() => CrearHandler().Handle(new("pablo@ejemplo.com", "mal"), default));

        Assert.True(usuario.EstaBloqueado(_reloj.AhoraUtc));

        var ex = await Assert.ThrowsAsync<NoAutorizadoException>(() =>
            CrearHandler().Handle(new("pablo@ejemplo.com", "Campo2026"), default));
        Assert.Contains("15 minutos", ex.Message); // HU-02: informa el tiempo restante
    }

    [Fact]
    public async Task Cada_intento_fallido_se_guarda()
    {
        _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));
        var guardadosAntes = _db.Guardados;

        await Assert.ThrowsAsync<NoAutorizadoException>(() => CrearHandler().Handle(new("pablo@ejemplo.com", "mal"), default));

        Assert.Equal(guardadosAntes + 1, _db.Guardados); // si no se guardara, el contador nunca llegaría a 5
    }

    [Fact]
    public async Task Pasados_15_minutos_puede_volver_a_entrar()
    {
        _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));
        for (var i = 0; i < 5; i++)
            await Assert.ThrowsAsync<NoAutorizadoException>(() => CrearHandler().Handle(new("pablo@ejemplo.com", "mal"), default));

        _reloj.Adelantar(TimeSpan.FromMinutes(16));

        var respuesta = await CrearHandler().Handle(new("pablo@ejemplo.com", "Campo2026"), default);
        Assert.NotEmpty(respuesta.Token);
    }

    [Fact]
    public async Task Cuenta_sin_activar_devuelve_prohibido()
    {
        var usuario = _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));
        typeof(Domain.Entities.Usuario).GetProperty("EmailConfirmado")!.SetValue(usuario, false);

        await Assert.ThrowsAsync<ProhibidoException>(() =>
            CrearHandler().Handle(new("pablo@ejemplo.com", "Campo2026"), default));
    }
}
