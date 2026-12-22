using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.Entities;

public class RegistroAuditoriaTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 21, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Sin_detalles_guarda_un_json_vacio()
    {
        var r = RegistroAuditoria.Crear(AccionAuditoria.CuentaActivada, 1, "Usuario", 1, Ahora);
        Assert.Equal("{}", r.Detalles);
    }

    [Fact]
    public void Tipo_de_entidad_es_obligatorio_y_tiene_largo_maximo()
    {
        Assert.Throws<DomainRuleException>(() => RegistroAuditoria.Crear(AccionAuditoria.CuentaActivada, 1, " ", 1, Ahora));
        Assert.Throws<DomainRuleException>(() =>
            RegistroAuditoria.Crear(AccionAuditoria.CuentaActivada, 1, new string('x', 51), 1, Ahora));
    }

    [Theory]
    [InlineData(AccionAuditoria.InicioSesionFallido, true)]
    [InlineData(AccionAuditoria.CuentaBloqueada, true)]
    [InlineData(AccionAuditoria.ContrasenaCambiada, true)]
    [InlineData(AccionAuditoria.ContrasenaRestablecida, true)]
    [InlineData(AccionAuditoria.InicioSesionExitoso, false)]
    [InlineData(AccionAuditoria.UsuarioRegistrado, false)]
    public void Identifica_los_eventos_de_seguridad(AccionAuditoria accion, bool esperado)
    {
        var r = RegistroAuditoria.Crear(accion, 1, "Usuario", 1, Ahora);
        Assert.Equal(esperado, r.EsEventoDeSeguridad());
    }

    [Fact]
    public void Entidad_nueva_recibe_su_Id_al_resolverse()
    {
        var usuario = Usuario.Crear("Nuevo", Email.Crear("nuevo@ejemplo.com"), "hash", 1, Ahora);
        var r = RegistroAuditoria.CrearSobreEntidadNueva(AccionAuditoria.UsuarioRegistrado, 7, usuario, Ahora);

        Assert.Null(r.EntidadId);
        Assert.Equal("Usuario", r.TipoEntidad);

        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(usuario, 42); // lo haría la base
        r.ResolverEntidadPendiente();

        Assert.Equal(42, r.EntidadId);
        Assert.Equal(7, r.UsuarioId); // el autor no cambia
        Assert.Null(r.EntidadPendiente);
    }

    [Fact]
    public void Sin_autor_y_sobre_un_usuario_nuevo_el_autor_es_ese_usuario()
    {
        var usuario = Usuario.Crear("Super", Email.Crear("super@ejemplo.com"), "hash", 4, Ahora);
        var r = RegistroAuditoria.CrearSobreEntidadNueva(AccionAuditoria.SuperAdministradorInicialCreado, null, usuario, Ahora);

        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(usuario, 1);
        r.ResolverEntidadPendiente();

        Assert.Equal(1, r.UsuarioId);
        Assert.Equal(1, r.EntidadId);
    }

    [Fact]
    public void No_se_puede_resolver_si_la_entidad_todavia_no_tiene_Id()
    {
        var usuario = Usuario.Crear("Nuevo", Email.Crear("nuevo@ejemplo.com"), "hash", 1, Ahora);
        var r = RegistroAuditoria.CrearSobreEntidadNueva(AccionAuditoria.UsuarioRegistrado, 7, usuario, Ahora);
        Assert.Throws<DomainRuleException>(r.ResolverEntidadPendiente);
    }
}
