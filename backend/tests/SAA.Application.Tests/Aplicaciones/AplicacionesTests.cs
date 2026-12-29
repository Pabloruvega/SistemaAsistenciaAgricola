using SAA.Application.Common.Exceptions;
using SAA.Application.Features.Aplicaciones.Commands.RegistrarAplicacion;
using SAA.Application.Features.Aplicaciones.Common;
using SAA.Application.Features.Aplicaciones.Queries.ListarAplicaciones;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Tests.Aplicaciones;

/// <summary>Fase 5: registro de aplicaciones en el ciclo activo (RF15, HU-15).</summary>
public class AplicacionesTests
{
    private sealed class CiclosFake : ICicloProductivoRepositorio
    {
        public List<CicloProductivo> Ciclos { get; } = [];
        public Task<CicloProductivo?> ObtenerActivoDeLoteAsync(int loteId, CancellationToken ct = default) =>
            Task.FromResult(Ciclos.FirstOrDefault(c => c.LoteId == loteId && c.EstaActivo));
        public Task<IReadOnlyList<CicloProductivo>> ListarEnCursoAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<CicloProductivo>>(Ciclos.Where(c => c.Estado == EstadoCiclo.EnCurso).ToList());
        public Task AgregarAsync(CicloProductivo ciclo, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class ProductosFake : IProductoCatalogoRepositorio
    {
        public List<ProductoCatalogo> Productos { get; } = [];
        public Task<ProductoCatalogo?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(Productos.FirstOrDefault(p => p.Id == id));
        public Task<IReadOnlyList<ProductoCatalogo>> ListarAsync(bool incluirInactivos, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<ProductoCatalogo>>(Productos.Where(p => incluirInactivos || p.Activo).ToList());
        public Task<bool> ExisteNombreAsync(string nombre, int? excluirId, CancellationToken ct = default) => Task.FromResult(false);
        public Task AgregarAsync(ProductoCatalogo producto, CancellationToken ct = default) => Task.CompletedTask;
    }

    private sealed class AplicacionesFake : IAplicacionRepositorio
    {
        public List<Aplicacion> Aplicaciones { get; } = [];
        private int _id = 1;
        public Task<IReadOnlyList<Aplicacion>> ListarDeCicloAsync(int cicloId, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<Aplicacion>>(Aplicaciones.Where(a => a.CicloId == cicloId)
                .OrderByDescending(a => a.FechaAplicacion).ThenByDescending(a => a.Id).ToList());
        public Task AgregarAsync(Aplicacion aplicacion, CancellationToken ct = default)
        {
            Id(aplicacion, _id++);
            Aplicaciones.Add(aplicacion);
            return Task.CompletedTask;
        }
    }

    private static T Id<T>(T e, int id) where T : BaseEntity
    {
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(e, id);
        return e;
    }

    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new(); // 19/12/2026
    private readonly CiclosFake _ciclos = new();
    private readonly ProductosFake _productos = new();
    private readonly AplicacionesFake _aplicaciones = new();
    private readonly Usuario _productor;
    private readonly Lote _lote;
    private readonly ProductoCatalogo _urea, _glifosato;

    public AplicacionesTests()
    {
        _productor = _db.AgregarUsuarioActivo("productor@test.com", "hash");
        _lote = Lote.Crear("Lote Norte", Perimetro.Crear([(-31.5, -68.5), (-31.5, -68.49), (-31.51, -68.49), (-31.51, -68.5)]), 10m, _productor.Id, Reloj.Inicio);
        _db.Lotes.Add(_lote);
        _db.SaveChangesAsync().Wait();
        var tomate = Id(TipoCultivo.Crear("Tomate para industria", 120, 7, 150, 25, 1, TipoRiego.Goteo, 30, 1, null, null, 89_800), 1);
        _ciclos.Ciclos.Add(Id(CicloProductivo.Planificar(_lote, tomate, null, ModalidadSiembra.Trasplante, 10, null, null, _productor.Id, Reloj.Inicio), 40));
        _urea = Id(ProductoCatalogo.Crear("Urea granulada", TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea, Reloj.Inicio), 7);
        _glifosato = Id(ProductoCatalogo.Crear("Glifosato 48%", TipoProducto.Herbicida, UnidadMedida.LitrosPorHectarea, Reloj.Inicio), 8);
        _productos.Productos.AddRange([_urea, _glifosato]);
    }

    private Task<AplicacionDto> Registrar(int productoId, DateOnly fecha, int? usuarioId = null, string rol = NombresRol.Productor,
        decimal dosis = 150m, UnidadMedida unidad = UnidadMedida.KilosPorHectarea) =>
        new RegistrarAplicacionHandler(new LoteRepositorioFake(_db), _ciclos, _aplicaciones, _productos, new UsuarioRepositorioFake(_db), _reloj, _db)
            .Handle(new RegistrarAplicacionCommand(usuarioId ?? _productor.Id, rol, _lote.Id, productoId, dosis, unidad, fecha, "Antes del trasplante"), default);

    private Task<IReadOnlyList<AplicacionDto>> Listar(int? usuarioId = null, string rol = NombresRol.Productor) =>
        new ListarAplicacionesHandler(new LoteRepositorioFake(_db), _ciclos, _aplicaciones, _productos, new UsuarioRepositorioFake(_db))
            .Handle(new ListarAplicacionesQuery(usuarioId ?? _productor.Id, rol, _lote.Id), default);

    [Fact]
    public async Task Registra_la_aplicacion_con_el_nombre_del_producto_y_de_quien_la_cargo()
    {
        var a = await Registrar(_urea.Id, new DateOnly(2026, 12, 15));

        Assert.Equal("Urea granulada", a.Producto);
        Assert.Equal(TipoProducto.Fertilizante, a.TipoProducto);
        Assert.Equal(150m, a.Dosis);
        Assert.Equal("Usuario de Prueba", a.RegistradaPor);
        Assert.Equal(40, Assert.Single(_aplicaciones.Aplicaciones).CicloId);
    }

    [Fact]
    public async Task Lista_de_la_mas_reciente_a_la_mas_antigua_aunque_el_producto_se_haya_desactivado()
    {
        await Registrar(_urea.Id, new DateOnly(2026, 12, 1));
        await Registrar(_glifosato.Id, new DateOnly(2026, 12, 10), unidad: UnidadMedida.LitrosPorHectarea, dosis: 2.5m);
        _glifosato.Desactivar();

        var lista = await Listar();

        Assert.Equal(2, lista.Count);
        Assert.Equal("Glifosato 48%", lista[0].Producto);
        Assert.Equal("Urea granulada", lista[1].Producto);
    }

    [Fact]
    public async Task El_administrador_ve_las_aplicaciones_pero_no_puede_registrar()
    {
        var admin = _db.AgregarUsuarioActivo("admin@test.com", "hash", NombresRol.Administrador);
        _db.SaveChangesAsync().Wait();
        await Registrar(_urea.Id, new DateOnly(2026, 12, 1));

        Assert.Single(await Listar(admin.Id, NombresRol.Administrador));
        await Assert.ThrowsAsync<ProhibidoException>(() => Registrar(_urea.Id, new DateOnly(2026, 12, 1), admin.Id, NombresRol.Administrador));
    }

    [Fact]
    public async Task Un_productor_sin_acceso_al_lote_recibe_404()
    {
        var otro = _db.AgregarUsuarioActivo("otro@test.com", "hash");
        _db.SaveChangesAsync().Wait();
        await Assert.ThrowsAsync<NotFoundException>(() => Registrar(_urea.Id, new DateOnly(2026, 12, 1), otro.Id));
        await Assert.ThrowsAsync<NotFoundException>(() => Listar(otro.Id));
    }

    [Fact]
    public async Task Producto_inexistente_es_404_y_desactivado_es_regla_de_dominio()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Registrar(99, new DateOnly(2026, 12, 1)));
        _urea.Desactivar();
        await Assert.ThrowsAsync<DomainRuleException>(() => Registrar(_urea.Id, new DateOnly(2026, 12, 1)));
    }

    [Fact]
    public async Task Sin_ciclo_activo_es_404()
    {
        _ciclos.Ciclos.Clear();
        await Assert.ThrowsAsync<NotFoundException>(() => Registrar(_urea.Id, new DateOnly(2026, 12, 1)));
        await Assert.ThrowsAsync<NotFoundException>(() => Listar());
    }

    [Fact]
    public async Task Fecha_futura_es_regla_de_dominio()
    {
        await Assert.ThrowsAsync<DomainRuleException>(() => Registrar(_urea.Id, new DateOnly(2026, 12, 20)));
    }

    [Fact]
    public void El_validador_pide_los_campos_obligatorios()
    {
        var v = new RegistrarAplicacionCommandValidator();
        var ok = new RegistrarAplicacionCommand(1, NombresRol.Productor, 1, 7, 150m, UnidadMedida.KilosPorHectarea, new DateOnly(2026, 12, 1), null);
        Assert.True(v.Validate(ok).IsValid);
        Assert.False(v.Validate(ok with { ProductoId = 0 }).IsValid);
        Assert.False(v.Validate(ok with { Dosis = 0 }).IsValid);
        Assert.False(v.Validate(ok with { FechaAplicacion = default }).IsValid);
        Assert.False(v.Validate(ok with { Unidad = (UnidadMedida)99 }).IsValid);
        Assert.False(v.Validate(ok with { Observaciones = new string('x', 1001) }).IsValid);
    }
}
