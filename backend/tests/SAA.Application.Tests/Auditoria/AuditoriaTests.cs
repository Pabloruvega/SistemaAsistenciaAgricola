using SAA.Application.Common.Exceptions;
using SAA.Application.Features.Auditoria.Queries.ListarRegistrosAuditoria;
using SAA.Application.Features.Usuarios.Commands.ActivarCuenta;
using SAA.Application.Features.Usuarios.Commands.ActualizarPerfil;
using SAA.Application.Features.Usuarios.Commands.CambiarContrasena;
using SAA.Application.Features.Usuarios.Commands.InicializarSuperAdministrador;
using SAA.Application.Features.Usuarios.Commands.IniciarSesion;
using SAA.Application.Features.Usuarios.Commands.RegistrarUsuario;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Enums;

namespace SAA.Application.Tests.Auditoria;

/// <summary>RNF13 / C07: las acciones críticas quedan en la bitácora, en la misma transacción.</summary>
public class AuditoriaTests
{
    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new();
    private readonly HasherFake _hasher = new();
    private readonly GeneradorTokenFake _generador = new();
    private readonly EmailFake _email = new();

    private RegistroAuditoriaRepositorioFake Auditoria() => new(_db);

    private IniciarSesionHandler Login() =>
        new(new UsuarioRepositorioFake(_db), _hasher, new TokenServiceFake(), Auditoria(), _reloj, _db);

    private RegistrarUsuarioHandler Registrar() => new(
        new UsuarioRepositorioFake(_db), new RolRepositorioFake(_db), new TokenUsuarioRepositorioFake(_db),
        _hasher, _generador, _email, Auditoria(), _reloj, _db);

    [Fact]
    public async Task Login_exitoso_queda_registrado_con_el_usuario()
    {
        var u = _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));

        await Login().Handle(new("pablo@ejemplo.com", "Campo2026"), default);

        var r = Assert.Single(_db.Auditoria);
        Assert.Equal(AccionAuditoria.InicioSesionExitoso, r.Accion);
        Assert.Equal(u.Id, r.UsuarioId);
        Assert.False(r.EsEventoDeSeguridad());
    }

    [Fact]
    public async Task Login_con_correo_no_registrado_se_registra_sin_usuario_y_se_guarda()
    {
        var antes = _db.Guardados;

        await Assert.ThrowsAsync<NoAutorizadoException>(() => Login().Handle(new("nadie@ejemplo.com", "Campo2026"), default));

        var r = Assert.Single(_db.Auditoria);
        Assert.Equal(AccionAuditoria.InicioSesionFallido, r.Accion);
        Assert.Null(r.UsuarioId);
        Assert.Contains("correo_no_registrado", r.Detalles);
        Assert.DoesNotContain("Campo2026", r.Detalles); // nunca la contraseña
        Assert.Equal(antes + 1, _db.Guardados);
    }

    [Fact]
    public async Task El_quinto_fallo_registra_el_bloqueo_y_los_siguientes_como_fallidos()
    {
        _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));

        for (var i = 0; i < 6; i++)
            await Assert.ThrowsAsync<NoAutorizadoException>(() => Login().Handle(new("pablo@ejemplo.com", "Mala2026"), default));

        var acciones = _db.Auditoria.Select(r => r.Accion).ToList();
        Assert.Equal(4, acciones.Take(4).Count(a => a == AccionAuditoria.InicioSesionFallido));
        Assert.Equal(AccionAuditoria.CuentaBloqueada, acciones[4]);
        Assert.Equal(AccionAuditoria.InicioSesionFallido, acciones[5]);
        Assert.Contains("cuenta_bloqueada", _db.Auditoria[5].Detalles);
        Assert.All(_db.Auditoria, r => Assert.True(r.EsEventoDeSeguridad()));
    }

    [Fact]
    public async Task Registrar_usuario_guarda_quien_lo_registro_y_el_Id_del_nuevo()
    {
        var dto = await Registrar().Handle(new(EjecutadoPorId: 99, "Juan", "juan@ejemplo.com", "Campo2026", "Productor"), default);

        var r = Assert.Single(_db.Auditoria);
        Assert.Equal(AccionAuditoria.UsuarioRegistrado, r.Accion);
        Assert.Equal(99, r.UsuarioId);
        Assert.Equal(dto.Id, r.EntidadId);
        Assert.Equal("Usuario", r.TipoEntidad);
        Assert.DoesNotContain("Campo2026", r.Detalles);
    }

    [Fact]
    public async Task Activar_y_cambiar_contrasena_quedan_registrados()
    {
        await Registrar().Handle(new(99, "Juan", "juan@ejemplo.com", "Campo2026", "Productor"), default);
        await new ActivarCuentaHandler(new TokenUsuarioRepositorioFake(_db), new UsuarioRepositorioFake(_db), _generador, Auditoria(), _reloj, _db)
            .Handle(new ActivarCuentaCommand(_email.Enviados[0].Token), default);
        var id = _db.Usuarios[0].Id;
        await new CambiarContrasenaHandler(new UsuarioRepositorioFake(_db), _hasher, Auditoria(), _reloj, _db)
            .Handle(new CambiarContrasenaCommand(id, "Campo2026", "Nueva2026"), default);

        Assert.Equal(
            new[] { AccionAuditoria.UsuarioRegistrado, AccionAuditoria.CuentaActivada, AccionAuditoria.ContrasenaCambiada },
            _db.Auditoria.Select(r => r.Accion).ToArray());
    }

    [Fact]
    public async Task Editar_perfil_sin_cambios_no_registra_nada()
    {
        var u = _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));
        var handler = new ActualizarPerfilHandler(new UsuarioRepositorioFake(_db), Auditoria(), _reloj, _db);

        await handler.Handle(new ActualizarPerfilCommand(u.Id, u.NombreCompleto), default);
        Assert.Empty(_db.Auditoria);

        await handler.Handle(new ActualizarPerfilCommand(u.Id, "Pablo Vega"), default);
        var r = Assert.Single(_db.Auditoria);
        Assert.Equal(AccionAuditoria.PerfilActualizado, r.Accion);
        Assert.Contains("Pablo Vega", r.Detalles);
    }

    [Fact]
    public async Task El_Super_Administrador_inicial_queda_como_autor_de_su_alta()
    {
        await new InicializarSuperAdministradorHandler(
                new UsuarioRepositorioFake(_db), new RolRepositorioFake(_db), _hasher, Auditoria(), _reloj, _db)
            .Handle(new InicializarSuperAdministradorCommand("super@ejemplo.com", "Campo2026", "Super"), default);

        var r = Assert.Single(_db.Auditoria);
        Assert.Equal(AccionAuditoria.SuperAdministradorInicialCreado, r.Accion);
        Assert.Equal(_db.Usuarios[0].Id, r.UsuarioId);
        Assert.Equal(_db.Usuarios[0].Id, r.EntidadId);
    }

    [Fact]
    public async Task Consulta_paginada_del_mas_reciente_al_mas_antiguo_y_solo_seguridad()
    {
        _db.AgregarUsuarioActivo("pablo@ejemplo.com", _hasher.Hash("Campo2026"));
        await Login().Handle(new("pablo@ejemplo.com", "Campo2026"), default);           // exitoso
        _reloj.Adelantar(TimeSpan.FromMinutes(1));
        await Assert.ThrowsAsync<NoAutorizadoException>(() => Login().Handle(new("pablo@ejemplo.com", "Mala2026"), default));
        _reloj.Adelantar(TimeSpan.FromMinutes(1));
        await Login().Handle(new("pablo@ejemplo.com", "Campo2026"), default);           // exitoso

        var consulta = new ListarRegistrosAuditoriaHandler(Auditoria());

        var pagina1 = await consulta.Handle(new ListarRegistrosAuditoriaQuery(Pagina: 1, TamanoPagina: 2), default);
        Assert.Equal(3, pagina1.Total);
        Assert.Equal(2, pagina1.Registros.Count);
        Assert.True(pagina1.Registros[0].Momento > pagina1.Registros[1].Momento);
        Assert.Equal("pablo@ejemplo.com", pagina1.Registros[0].UsuarioEmail);

        var seguridad = await consulta.Handle(new ListarRegistrosAuditoriaQuery(SoloSeguridad: true), default);
        var unico = Assert.Single(seguridad.Registros);
        Assert.Equal("InicioSesionFallido", unico.Accion);
        Assert.Equal("credenciales_invalidas", unico.Detalles.GetProperty("motivo").GetString());
    }

    [Theory]
    [InlineData("InicioSesionFallido", true)]
    [InlineData("3", false)]          // Enum.TryParse lo aceptaría: el validator no
    [InlineData("NoExiste", false)]
    public void Validator_solo_acepta_nombres_de_accion(string accion, bool valido)
    {
        var resultado = new ListarRegistrosAuditoriaQueryValidator().Validate(new ListarRegistrosAuditoriaQuery(Accion: accion));
        Assert.Equal(valido, resultado.IsValid);
    }

    [Fact]
    public void Validator_limita_el_tamano_de_pagina()
    {
        var v = new ListarRegistrosAuditoriaQueryValidator();
        Assert.False(v.Validate(new ListarRegistrosAuditoriaQuery(TamanoPagina: 101)).IsValid);
        Assert.False(v.Validate(new ListarRegistrosAuditoriaQuery(Pagina: 0)).IsValid);
        Assert.True(v.Validate(new ListarRegistrosAuditoriaQuery()).IsValid);
    }
}
