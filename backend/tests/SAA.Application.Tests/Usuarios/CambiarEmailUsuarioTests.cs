using SAA.Application.Common.Exceptions;
using SAA.Application.Features.Usuarios.Commands.ActivarCuenta;
using SAA.Application.Features.Usuarios.Commands.CambiarEmailUsuario;
using SAA.Application.Features.Usuarios.Commands.RegistrarUsuario;
using SAA.Application.Features.Usuarios.Queries.ListarUsuarios;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Constants;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Application.Tests.Usuarios;

/// <summary>RF04: el correo solo lo cambia el Administrador (o el Super Administrador).</summary>
public class CambiarEmailUsuarioTests
{
    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new();
    private readonly HasherFake _hasher = new();
    private readonly GeneradorTokenFake _generador = new();
    private readonly EmailFake _email = new();

    private CambiarEmailUsuarioHandler Cambiar() => new(
        new UsuarioRepositorioFake(_db), new TokenUsuarioRepositorioFake(_db), _generador, _email,
        new RegistroAuditoriaRepositorioFake(_db), _reloj, _db);

    private ActivarCuentaHandler Activar() => new(
        new TokenUsuarioRepositorioFake(_db), new UsuarioRepositorioFake(_db), _generador,
        new RegistroAuditoriaRepositorioFake(_db), _reloj, _db);

    [Fact]
    public async Task Cambia_el_correo_de_una_cuenta_activa_sin_reenviar_nada()
    {
        var admin = _db.AgregarUsuarioActivo("admin@ejemplo.com", "h", NombresRol.Administrador);
        var productor = _db.AgregarUsuarioActivo("viejo@ejemplo.com", "h");

        var dto = await Cambiar().Handle(new(admin.Id, productor.Id, "Nuevo@Ejemplo.com"), default);

        Assert.Equal("nuevo@ejemplo.com", dto.Email); // normalizado por el Value Object
        Assert.True(dto.EmailConfirmado);
        Assert.Empty(_email.Enviados);

        var r = Assert.Single(_db.Auditoria);
        Assert.Equal(AccionAuditoria.EmailCambiado, r.Accion);
        Assert.Equal(admin.Id, r.UsuarioId);
        Assert.Equal(productor.Id, r.EntidadId);
        Assert.Contains("viejo@ejemplo.com", r.Detalles);
    }

    [Fact]
    public async Task Cuenta_sin_activar_recibe_un_enlace_nuevo_y_el_viejo_deja_de_servir()
    {
        var admin = _db.AgregarUsuarioActivo("admin@ejemplo.com", "h", NombresRol.Administrador);
        await new RegistrarUsuarioHandler(
                new UsuarioRepositorioFake(_db), new RolRepositorioFake(_db), new TokenUsuarioRepositorioFake(_db),
                _hasher, _generador, _email, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db)
            .Handle(new(admin.Id, "Juan", "juan@ejemplo.con", "Campo2026", "Productor"), default); // correo mal escrito
        var juan = _db.Usuarios.Single(u => u.Email.Value == "juan@ejemplo.con");
        var tokenViejo = _email.Enviados[0].Token;

        await Cambiar().Handle(new(admin.Id, juan.Id, "juan@ejemplo.com"), default);

        var reenvio = _email.Enviados[1];
        Assert.Equal(("juan@ejemplo.com", "activacion"), (reenvio.Para, reenvio.Tipo));
        await Assert.ThrowsAsync<DomainRuleException>(() => Activar().Handle(new ActivarCuentaCommand(tokenViejo), default));
        await Activar().Handle(new ActivarCuentaCommand(reenvio.Token), default);
        Assert.True(juan.EmailConfirmado);
    }

    [Fact]
    public async Task Correo_de_otro_usuario_devuelve_conflicto()
    {
        var admin = _db.AgregarUsuarioActivo("admin@ejemplo.com", "h", NombresRol.Administrador);
        var productor = _db.AgregarUsuarioActivo("productor@ejemplo.com", "h");

        await Assert.ThrowsAsync<ConflictoException>(() =>
            Cambiar().Handle(new(admin.Id, productor.Id, "admin@ejemplo.com"), default));
        Assert.Empty(_db.Auditoria);
    }

    [Fact]
    public async Task Un_Administrador_no_puede_cambiar_el_correo_del_Super_Administrador()
    {
        var admin = _db.AgregarUsuarioActivo("admin@ejemplo.com", "h", NombresRol.Administrador);
        var super = _db.AgregarUsuarioActivo("super@ejemplo.com", "h", NombresRol.SuperAdministrador);

        await Assert.ThrowsAsync<ProhibidoException>(() => Cambiar().Handle(new(admin.Id, super.Id, "otro@ejemplo.com"), default));

        var dto = await Cambiar().Handle(new(super.Id, super.Id, "otro@ejemplo.com"), default);
        Assert.Equal("otro@ejemplo.com", dto.Email);
    }

    [Fact]
    public async Task Usuario_inexistente_devuelve_no_encontrado()
    {
        var admin = _db.AgregarUsuarioActivo("admin@ejemplo.com", "h", NombresRol.Administrador);
        await Assert.ThrowsAsync<NotFoundException>(() => Cambiar().Handle(new(admin.Id, 999, "x@ejemplo.com"), default));
    }

    [Fact]
    public async Task Listar_devuelve_los_usuarios_con_su_rol()
    {
        _db.AgregarUsuarioActivo("admin@ejemplo.com", "h", NombresRol.Administrador);
        _db.AgregarUsuarioActivo("productor@ejemplo.com", "h");

        var lista = await new ListarUsuariosHandler(new UsuarioRepositorioFake(_db)).Handle(new ListarUsuariosQuery(), default);

        Assert.Equal(2, lista.Count);
        Assert.Contains(lista, u => u.Rol == NombresRol.Administrador);
    }
}
