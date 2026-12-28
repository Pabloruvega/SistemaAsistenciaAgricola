using SAA.Application.Common.Exceptions;
using SAA.Application.Features.Productos.Commands.CambiarEstadoProducto;
using SAA.Application.Features.Productos.Commands.CrearProducto;
using SAA.Application.Features.Productos.Commands.EditarProducto;
using SAA.Application.Features.Productos.Queries.ListarProductos;
using SAA.Application.Tests.Fakes;
using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Tests.Productos;

/// <summary>Fase 5: catálogo de productos (RF14, HU-14).</summary>
public class ProductosTests
{
    private sealed class ProductosFake : IProductoCatalogoRepositorio
    {
        public List<ProductoCatalogo> Productos { get; } = [];
        private int _id = 1;
        public Task<ProductoCatalogo?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(Productos.FirstOrDefault(p => p.Id == id));
        public Task<IReadOnlyList<ProductoCatalogo>> ListarAsync(bool incluirInactivos, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<ProductoCatalogo>>(Productos.Where(p => incluirInactivos || p.Activo).OrderBy(p => p.NombreComercial).ToList());
        public Task<bool> ExisteNombreAsync(string nombre, int? excluirId, CancellationToken ct = default) =>
            Task.FromResult(Productos.Any(p => string.Equals(p.NombreComercial, nombre, StringComparison.OrdinalIgnoreCase) && p.Id != excluirId));
        public Task AgregarAsync(ProductoCatalogo producto, CancellationToken ct = default)
        {
            typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(producto, _id++);
            Productos.Add(producto);
            return Task.CompletedTask;
        }
    }

    private readonly BaseEnMemoria _db = new();
    private readonly Reloj _reloj = new();
    private readonly ProductosFake _productos = new();
    private const int SuperAdminId = 1;

    private Task<Features.Productos.Common.ProductoDto> Crear(string nombre, TipoProducto tipo = TipoProducto.Herbicida, UnidadMedida unidad = UnidadMedida.LitrosPorHectarea) =>
        new CrearProductoHandler(_productos, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db)
            .Handle(new CrearProductoCommand(SuperAdminId, nombre, tipo, unidad), default);

    private Task<Features.Productos.Common.ProductoDto> Editar(int id, string nombre, TipoProducto tipo, UnidadMedida unidad) =>
        new EditarProductoHandler(_productos, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db)
            .Handle(new EditarProductoCommand(SuperAdminId, id, nombre, tipo, unidad), default);

    private Task<Features.Productos.Common.ProductoDto> CambiarEstado(int id, bool activo) =>
        new CambiarEstadoProductoHandler(_productos, new RegistroAuditoriaRepositorioFake(_db), _reloj, _db)
            .Handle(new CambiarEstadoProductoCommand(SuperAdminId, id, activo), default);

    private Task<IReadOnlyList<Features.Productos.Common.ProductoDto>> Listar(string rol, bool inactivos) =>
        new ListarProductosHandler(_productos).Handle(new ListarProductosQuery(rol, inactivos), default);

    [Fact]
    public async Task Crea_el_producto_y_lo_audita()
    {
        var p = await Crear("Glifosato 48%");

        Assert.True(p.Activo);
        Assert.Equal("Glifosato 48%", p.NombreComercial);
        var registro = Assert.Single(_db.Auditoria);
        Assert.Equal(AccionAuditoria.ProductoCreado, registro.Accion);
        Assert.Equal(p.Id, registro.EntidadId);
    }

    [Fact]
    public async Task No_permite_dos_productos_con_el_mismo_nombre_aunque_cambien_mayusculas_o_espacios()
    {
        await Crear("Glifosato 48%");
        await Assert.ThrowsAsync<ConflictoException>(() => Crear("  glifosato   48% "));
    }

    [Fact]
    public async Task Editar_puede_mantener_su_propio_nombre_pero_no_tomar_el_de_otro()
    {
        var a = await Crear("Urea", TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea);
        await Crear("Glifosato");

        var editado = await Editar(a.Id, "Urea", TipoProducto.Fertilizante, UnidadMedida.LitrosPorHectarea);
        Assert.Equal(UnidadMedida.LitrosPorHectarea, editado.UnidadPorDefecto);
        Assert.Equal(AccionAuditoria.ProductoEditado, _db.Auditoria[^1].Accion);

        await Assert.ThrowsAsync<ConflictoException>(() => Editar(a.Id, "GLIFOSATO", TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea));
    }

    [Fact]
    public async Task Editar_sin_cambios_no_genera_auditoria()
    {
        var a = await Crear("Urea", TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea);
        var antes = _db.Auditoria.Count;
        await Editar(a.Id, "Urea", TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea);
        Assert.Equal(antes, _db.Auditoria.Count);
    }

    [Fact]
    public async Task Editar_o_cambiar_estado_de_un_producto_inexistente_es_404()
    {
        await Assert.ThrowsAsync<NotFoundException>(() => Editar(99, "X", TipoProducto.Otro, UnidadMedida.LitrosPorHectarea));
        await Assert.ThrowsAsync<NotFoundException>(() => CambiarEstado(99, false));
    }

    [Fact]
    public async Task Desactivado_desaparece_para_los_demas_roles_pero_el_super_administrador_lo_ve()
    {
        var a = await Crear("Urea");
        await Crear("Glifosato");
        await CambiarEstado(a.Id, false);

        Assert.Equal(AccionAuditoria.ProductoDesactivado, _db.Auditoria[^1].Accion);
        Assert.Single(await Listar(NombresRol.Productor, inactivos: true)); // el pedido de inactivos se ignora
        Assert.Single(await Listar(NombresRol.SuperAdministrador, inactivos: false));
        Assert.Equal(2, (await Listar(NombresRol.SuperAdministrador, inactivos: true)).Count);

        var reactivado = await CambiarEstado(a.Id, true);
        Assert.True(reactivado.Activo);
        Assert.Equal(AccionAuditoria.ProductoReactivado, _db.Auditoria[^1].Accion);
    }

    [Fact]
    public async Task Desactivar_dos_veces_es_regla_de_dominio()
    {
        var a = await Crear("Urea");
        await CambiarEstado(a.Id, false);
        await Assert.ThrowsAsync<DomainRuleException>(() => CambiarEstado(a.Id, false));
    }

    [Fact]
    public void El_validador_exige_nombre_y_valores_validos()
    {
        var v = new CrearProductoCommandValidator();
        Assert.True(v.Validate(new CrearProductoCommand(1, "Urea", TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea)).IsValid);
        Assert.False(v.Validate(new CrearProductoCommand(1, "  ", TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea)).IsValid);
        Assert.False(v.Validate(new CrearProductoCommand(1, new string('x', 151), TipoProducto.Fertilizante, UnidadMedida.KilosPorHectarea)).IsValid);
        Assert.False(v.Validate(new CrearProductoCommand(1, "Urea", (TipoProducto)99, UnidadMedida.KilosPorHectarea)).IsValid);
        Assert.False(v.Validate(new CrearProductoCommand(1, "Urea", TipoProducto.Fertilizante, (UnidadMedida)99)).IsValid);
    }
}
