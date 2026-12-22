using SAA.Application.Common.Exceptions;
using SAA.Application.Features.Usuarios.Commands.ActivarCuenta;
using SAA.Application.Features.Usuarios.Commands.IniciarSesion;
using SAA.Application.Features.Usuarios.Commands.RegistrarUsuario;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Exceptions;

namespace SAA.Application.Tests.Usuarios;

public class RegistroYActivacionTests
{
    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new();
    private readonly HasherFake _hasher = new();
    private readonly GeneradorTokenFake _generador = new();
    private readonly EmailFake _email = new();

    private RegistrarUsuarioHandler Registrar() => new(
        new UsuarioRepositorioFake(_db), new RolRepositorioFake(_db), new TokenUsuarioRepositorioFake(_db),
        _hasher, _generador, _email, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db);

    private ActivarCuentaHandler Activar() => new(
        new TokenUsuarioRepositorioFake(_db), new UsuarioRepositorioFake(_db), _generador, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db);

    private IniciarSesionHandler Login() =>
        new(new UsuarioRepositorioFake(_db), _hasher, new TokenServiceFake(), new RegistroAuditoriaRepositorioFake(_db), _reloj, _db);

    private static RegistrarUsuarioCommand Comando(string email = "nuevo@ejemplo.com") =>
        new(EjecutadoPorId: 99, "Productor Nuevo", email, "Campo2026", "Productor");

    [Fact]
    public async Task Registrar_crea_usuario_sin_activar_con_hash_y_envia_enlace()
    {
        var dto = await Registrar().Handle(Comando(), default);

        var usuario = Assert.Single(_db.Usuarios);
        Assert.False(dto.EmailConfirmado);
        Assert.Equal("hash:Campo2026", usuario.HashContrasena); // nunca en texto plano (RNF07)

        var correo = Assert.Single(_email.Enviados);
        Assert.Equal(("nuevo@ejemplo.com", "activacion"), (correo.Para, correo.Tipo));

        var token = Assert.Single(_db.Tokens);
        Assert.Equal($"sha:{correo.Token}", token.HashToken); // en la base solo queda el hash
    }

    [Fact]
    public async Task Usuario_y_token_se_guardan_en_una_sola_transaccion()
    {
        var antes = _db.Guardados;
        await Registrar().Handle(Comando(), default);
        Assert.Equal(antes + 1, _db.Guardados);
        Assert.Equal(_db.Usuarios[0].Id, _db.Tokens[0].UsuarioId);
    }

    [Fact]
    public async Task Correo_duplicado_devuelve_conflicto()
    {
        await Registrar().Handle(Comando(), default);
        await Assert.ThrowsAsync<ConflictoException>(() => Registrar().Handle(Comando("NUEVO@ejemplo.com"), default));
    }

    [Fact]
    public async Task Flujo_completo_registrar_activar_e_iniciar_sesion()
    {
        await Registrar().Handle(Comando(), default);
        await Assert.ThrowsAsync<ProhibidoException>(() => Login().Handle(new("nuevo@ejemplo.com", "Campo2026"), default));

        await Activar().Handle(new ActivarCuentaCommand(_email.Enviados[0].Token), default);

        var sesion = await Login().Handle(new("nuevo@ejemplo.com", "Campo2026"), default);
        Assert.True(sesion.Usuario.EmailConfirmado);
    }

    [Fact]
    public async Task El_enlace_de_activacion_sirve_una_sola_vez()
    {
        await Registrar().Handle(Comando(), default);
        var token = _email.Enviados[0].Token;

        await Activar().Handle(new ActivarCuentaCommand(token), default);
        await Assert.ThrowsAsync<DomainRuleException>(() => Activar().Handle(new ActivarCuentaCommand(token), default));
    }

    [Fact]
    public async Task El_enlace_de_activacion_vence_a_las_48_horas()
    {
        await Registrar().Handle(Comando(), default);
        _reloj.Adelantar(TimeSpan.FromHours(49));

        await Assert.ThrowsAsync<DomainRuleException>(() =>
            Activar().Handle(new ActivarCuentaCommand(_email.Enviados[0].Token), default));
    }

    [Fact]
    public async Task Token_inventado_no_activa_nada()
    {
        await Assert.ThrowsAsync<DomainRuleException>(() => Activar().Handle(new ActivarCuentaCommand("inventado"), default));
    }
}
