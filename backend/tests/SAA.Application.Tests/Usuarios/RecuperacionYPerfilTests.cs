using SAA.Application.Features.Usuarios.Commands.CambiarContrasena;
using SAA.Application.Features.Usuarios.Commands.RestablecerContrasena;
using SAA.Application.Features.Usuarios.Commands.SolicitarRecuperacion;
using SAA.Application.Features.Usuarios.Commands.RegistrarUsuario;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Exceptions;

namespace SAA.Application.Tests.Usuarios;

public class RecuperacionYPerfilTests
{
    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new();
    private readonly HasherFake _hasher = new();
    private readonly GeneradorTokenFake _generador = new();
    private readonly EmailFake _email = new();

    private SolicitarRecuperacionHandler Solicitar() => new(
        new UsuarioRepositorioFake(_db), new TokenUsuarioRepositorioFake(_db), _generador, _email, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db);

    private RestablecerContrasenaHandler Restablecer() => new(
        new TokenUsuarioRepositorioFake(_db), new UsuarioRepositorioFake(_db), _hasher, _generador, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db);

    [Fact]
    public async Task Correo_inexistente_no_falla_ni_envia_nada()
    {
        await Solicitar().Handle(new SolicitarRecuperacionCommand("nadie@ejemplo.com"), default);
        Assert.Empty(_email.Enviados); // misma respuesta que si existiera (HU-03)
    }

    [Fact]
    public async Task Restablecer_cambia_la_contrasena_y_el_enlace_no_se_puede_reusar()
    {
        var usuario = _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));
        await Solicitar().Handle(new SolicitarRecuperacionCommand("pablo@ejemplo.com"), default);
        var token = Assert.Single(_email.Enviados).Token;

        await Restablecer().Handle(new RestablecerContrasenaCommand(token, "Nueva2026"), default);

        Assert.Equal("hash:Nueva2026", usuario.HashContrasena);
        await Assert.ThrowsAsync<DomainRuleException>(() =>
            Restablecer().Handle(new RestablecerContrasenaCommand(token, "Otra2026"), default)); // RNF12
    }

    [Fact]
    public async Task El_enlace_de_recuperacion_vence_a_los_30_minutos()
    {
        _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));
        await Solicitar().Handle(new SolicitarRecuperacionCommand("pablo@ejemplo.com"), default);
        _reloj.Adelantar(TimeSpan.FromMinutes(31));

        await Assert.ThrowsAsync<DomainRuleException>(() =>
            Restablecer().Handle(new RestablecerContrasenaCommand(_email.Enviados[0].Token, "Nueva2026"), default));
    }

    [Fact]
    public async Task Pedir_un_enlace_nuevo_invalida_el_anterior()
    {
        _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));
        await Solicitar().Handle(new SolicitarRecuperacionCommand("pablo@ejemplo.com"), default);
        await Solicitar().Handle(new SolicitarRecuperacionCommand("pablo@ejemplo.com"), default);

        await Assert.ThrowsAsync<DomainRuleException>(() =>
            Restablecer().Handle(new RestablecerContrasenaCommand(_email.Enviados[0].Token, "Nueva2026"), default));
        await Restablecer().Handle(new RestablecerContrasenaCommand(_email.Enviados[1].Token, "Nueva2026"), default);
    }

    [Fact]
    public async Task Cambiar_contrasena_con_la_actual_incorrecta_no_aplica_cambios()
    {
        var usuario = _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));
        var handler = new CambiarContrasenaHandler(new UsuarioRepositorioFake(_db), _hasher, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db);

        await Assert.ThrowsAsync<DomainRuleException>(() =>
            handler.Handle(new CambiarContrasenaCommand(usuario.Id, "Equivocada1", "Nueva2026"), default));
        Assert.Equal("hash:Campo2026", usuario.HashContrasena); // HU-04: no aplica cambios
    }

    [Theory]
    [InlineData("", "nuevo@ejemplo.com", "Campo2026", "Productor")]               // nombre vacío
    [InlineData("Pablo", "no-es-correo", "Campo2026", "Productor")]               // correo inválido
    [InlineData("Pablo", "nuevo@ejemplo.com", "corta", "Productor")]              // contraseña débil
    [InlineData("Pablo", "nuevo@ejemplo.com", "Campo2026", "SuperAdministrador")] // rol no asignable
    public void Validator_de_registro_rechaza_datos_invalidos(string nombre, string email, string contrasena, string rol)
    {
        var resultado = new RegistrarUsuarioCommandValidator().Validate(new RegistrarUsuarioCommand(1, nombre, email, contrasena, rol));
        Assert.False(resultado.IsValid);
    }

    [Fact]
    public void Validator_de_registro_acepta_datos_validos()
    {
        var resultado = new RegistrarUsuarioCommandValidator()
            .Validate(new RegistrarUsuarioCommand(1, "Pablo Vega", "nuevo@ejemplo.com", "Campo2026", "Productor"));
        Assert.True(resultado.IsValid);
    }
}
