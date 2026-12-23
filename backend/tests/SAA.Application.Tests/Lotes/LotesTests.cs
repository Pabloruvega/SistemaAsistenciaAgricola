using SAA.Application.Common.Exceptions;
using SAA.Application.Features.Lotes.Commands.CrearLote;
using SAA.Application.Features.Lotes.Commands.EditarLote;
using SAA.Application.Features.Lotes.Commands.EliminarLote;
using SAA.Application.Features.Lotes.Common;
using SAA.Application.Features.Lotes.Queries.ListarLotes;
using SAA.Application.Features.Lotes.Queries.ObtenerLote;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Constants;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Application.Tests.Lotes;

/// <summary>RF05 a RF08: crear, editar, eliminar (lógico) y listar lotes, con sus permisos.</summary>
public class LotesTests
{
    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new();
    private readonly CalculadoraSuperficieFake _calculadora = new();

    private const int Productor = 10;
    private const int Otro = 20;
    private const int Admin = 30;

    private static readonly PuntoDto[] Cuadrado =
    [
        new(-31.5000, -68.5000), new(-31.5000, -68.4990), new(-31.5009, -68.4990), new(-31.5009, -68.5000)
    ];

    private LoteRepositorioFake Repo() => new(_db);
    private RegistroAuditoriaRepositorioFake Auditoria() => new(_db);

    private Task<LoteDto> Crear(int usuario = Productor, string rol = NombresRol.Productor, PuntoDto[]? puntos = null) =>
        new CrearLoteHandler(Repo(), _calculadora, Auditoria(), _reloj, _db)
            .Handle(new CrearLoteCommand(usuario, rol, "Lote Norte", puntos ?? Cuadrado,
                new UbicacionDto(ProvinciaNombre: "San Juan")), default);

    private EditarLoteHandler Editar() => new(Repo(), _calculadora, Auditoria(), _reloj, _db);

    [Fact]
    public async Task Crear_calcula_la_superficie_y_deja_al_creador_como_propietario()
    {
        var dto = await Crear();

        Assert.True(dto.Id > 0);
        Assert.Equal(12.3456m, dto.SuperficieHectareas);
        Assert.Equal("Propietario", dto.NivelAcceso);
        Assert.True(dto.PuedeEditar && dto.PuedeEliminar);
        Assert.Equal("San Juan", dto.Ubicacion.ProvinciaNombre);
        Assert.Equal(4, dto.Perimetro.Count);

        var r = Assert.Single(_db.Auditoria);
        Assert.Equal((AccionAuditoria.LoteCreado, Productor, dto.Id), (r.Accion, r.UsuarioId, r.EntidadId));
    }

    [Fact]
    public async Task El_Administrador_no_puede_crear_lotes()
    {
        await Assert.ThrowsAsync<ProhibidoException>(() => Crear(Admin, NombresRol.Administrador));
        Assert.Empty(_db.Lotes);
    }

    [Fact]
    public async Task Perimetro_con_lineas_cruzadas_se_rechaza_sin_guardar_nada()
    {
        var moño = new[] { Cuadrado[0], Cuadrado[2], Cuadrado[1], Cuadrado[3] };

        await Assert.ThrowsAsync<DomainRuleException>(() => Crear(puntos: moño));
        Assert.Empty(_db.Lotes);
        Assert.Equal(0, _calculadora.Llamadas);
    }

    [Fact]
    public async Task Editar_solo_el_nombre_no_recalcula_la_superficie()
    {
        var lote = await Crear();

        var dto = await Editar().Handle(new EditarLoteCommand(Productor, NombresRol.Productor, lote.Id, "Lote Sur", Cuadrado), default);

        Assert.Equal("Lote Sur", dto.Nombre);
        Assert.Equal(1, _calculadora.Llamadas); // solo la del alta
        Assert.Contains("\"nombre\"", _db.Auditoria[^1].Detalles);
    }

    [Fact]
    public async Task Cambiar_el_perimetro_recalcula_la_superficie()
    {
        var lote = await Crear();
        _calculadora.Hectareas = 30m;
        PuntoDto[] triangulo = [new(-31.50, -68.50), new(-31.50, -68.48), new(-31.52, -68.49)];

        var dto = await Editar().Handle(new EditarLoteCommand(Productor, NombresRol.Productor, lote.Id, lote.Nombre, triangulo), default);

        Assert.Equal(30m, dto.SuperficieHectareas);
        Assert.Equal(3, dto.Perimetro.Count);
        var r = _db.Auditoria[^1];
        Assert.Equal(AccionAuditoria.LoteEditado, r.Accion);
        Assert.Contains("perimetro", r.Detalles);
    }

    [Fact]
    public async Task Editar_sin_cambios_no_guarda_ni_audita()
    {
        var lote = await Crear();
        var guardados = _db.Guardados;

        await Editar().Handle(new EditarLoteCommand(Productor, NombresRol.Productor, lote.Id, lote.Nombre, Cuadrado,
            new UbicacionDto(ProvinciaNombre: "San Juan")), default);

        Assert.Equal(guardados, _db.Guardados);
        Assert.Single(_db.Auditoria);
    }

    [Fact]
    public async Task Un_usuario_sin_acceso_recibe_404_y_el_Administrador_403()
    {
        var lote = await Crear();
        var cmd = (int u, string rol) => new EditarLoteCommand(u, rol, lote.Id, "X", Cuadrado);

        await Assert.ThrowsAsync<NotFoundException>(() => Editar().Handle(cmd(Otro, NombresRol.Productor), default));
        await Assert.ThrowsAsync<ProhibidoException>(() => Editar().Handle(cmd(Admin, NombresRol.Administrador), default));
    }

    [Fact]
    public async Task Eliminar_desactiva_el_lote_lo_saca_del_listado_y_lo_audita()
    {
        var lote = await Crear();

        await new EliminarLoteHandler(Repo(), Auditoria(), _reloj, _db)
            .Handle(new EliminarLoteCommand(Productor, NombresRol.Productor, lote.Id), default);

        Assert.False(_db.Lotes[0].EstaActivo);
        Assert.Equal(AccionAuditoria.LoteEliminado, _db.Auditoria[^1].Accion);
        var lista = await new ListarLotesHandler(Repo()).Handle(new ListarLotesQuery(Productor, NombresRol.Productor), default);
        Assert.Empty(lista);
        await Assert.ThrowsAsync<NotFoundException>(() =>
            new ObtenerLoteHandler(Repo()).Handle(new ObtenerLoteQuery(Productor, NombresRol.Productor, lote.Id), default));
    }

    [Fact]
    public async Task El_Administrador_no_puede_eliminar_un_lote()
    {
        var lote = await Crear();

        await Assert.ThrowsAsync<ProhibidoException>(() => new EliminarLoteHandler(Repo(), Auditoria(), _reloj, _db)
            .Handle(new EliminarLoteCommand(Admin, NombresRol.Administrador, lote.Id), default));
        Assert.True(_db.Lotes[0].EstaActivo);
    }

    [Fact]
    public async Task Cada_productor_ve_solo_sus_lotes_y_el_Administrador_ve_todos_sin_editar()
    {
        await Crear(Productor);
        await Crear(Otro);
        var listar = new ListarLotesHandler(Repo());

        var mios = await listar.Handle(new ListarLotesQuery(Productor, NombresRol.Productor), default);
        var todos = await listar.Handle(new ListarLotesQuery(Admin, NombresRol.Administrador), default);

        Assert.Single(mios);
        Assert.Equal(2, todos.Count);
        Assert.All(todos, l => Assert.False(l.PuedeEditar));
        Assert.All(todos, l => Assert.Null(l.NivelAcceso));
    }

    [Fact]
    public void Validator_exige_nombre_y_al_menos_tres_puntos_en_rango()
    {
        var v = new CrearLoteCommandValidator();
        Assert.True(v.Validate(new CrearLoteCommand(1, NombresRol.Productor, "Lote", Cuadrado)).IsValid);
        Assert.False(v.Validate(new CrearLoteCommand(1, NombresRol.Productor, "", Cuadrado)).IsValid);
        Assert.False(v.Validate(new CrearLoteCommand(1, NombresRol.Productor, "Lote", Cuadrado.Take(2).ToArray())).IsValid);
        Assert.False(v.Validate(new CrearLoteCommand(1, NombresRol.Productor, "Lote",
            [new(-95, -68), new(-31, -68), new(-31, -67)])).IsValid);
    }
}
