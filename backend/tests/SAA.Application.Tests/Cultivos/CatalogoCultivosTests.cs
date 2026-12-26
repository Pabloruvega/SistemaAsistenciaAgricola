using SAA.Application.Features.Cultivos.Queries.ListarCatalogoCultivos;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;

namespace SAA.Application.Tests.Cultivos;

/// <summary>Catálogo de cultivos y variedades (Fase 3).</summary>
public class CatalogoCultivosTests
{
    private sealed class RepositorioFake(List<TipoCultivo> cultivos, List<VariedadCultivo> variedades) : ITipoCultivoRepositorio
    {
        public Task<TipoCultivo?> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(cultivos.FirstOrDefault(c => c.Id == id));

        public Task<IReadOnlyList<TipoCultivo>> ListarAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<TipoCultivo>>(cultivos.OrderBy(c => c.Nombre).ToList());

        public Task<IReadOnlyList<VariedadCultivo>> ListarVariedadesAsync(IReadOnlyCollection<int>? ids = null, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<VariedadCultivo>>(variedades
                .Where(v => v.Activo && (ids is null || ids.Contains(v.TipoCultivoId)))
                .OrderBy(v => v.Nombre).ToList());

        public Task<VariedadCultivo?> ObtenerVariedadPorIdAsync(int id, CancellationToken ct = default) =>
            Task.FromResult(variedades.FirstOrDefault(v => v.Id == id));
    }

    private static T ConId<T>(T entidad, int id) where T : BaseEntity
    {
        typeof(BaseEntity).GetProperty(nameof(BaseEntity.Id))!.SetValue(entidad, id);
        return entidad;
    }

    private static (List<TipoCultivo>, List<VariedadCultivo>) Datos()
    {
        var tomate = ConId(TipoCultivo.Crear("Tomate para industria", 120, 7, 150, 25, 1, TipoRiego.Goteo, 30, 1, null, null, 89_800,
            "Solanum lycopersicum", [9, 10, 11]), 1);
        var ajo = ConId(TipoCultivo.Crear("Ajo", 240, 15, 50, 8, 1, TipoRiego.Surco, null, null, 7_000, null, 11_000,
            "Allium sativum", [2, 3, 4]), 3);
        var inactivo = ConId(TipoCultivo.Crear("Alfalfa", 200, 0, 20, 1.4m, 1, TipoRiego.Surco, null, null, 2.2m, 83, 15_000), 9);
        inactivo.Desactivar();

        var hm1892 = ConId(VariedadCultivo.Crear(1, "HM 1892", "Harris Moran", 115, null, 91_400), 1);
        var hm7883 = ConId(VariedadCultivo.Crear(1, "HM 7883", "Harris Moran", 113), 2);
        var morado = ConId(VariedadCultivo.Crear(3, "Morado INTA", "INTA EEA La Consulta", 230), 9);
        var dadaDeBaja = ConId(VariedadCultivo.Crear(3, "Vieja", null), 99);
        dadaDeBaja.Desactivar();

        return ([tomate, ajo, inactivo], [hm1892, hm7883, morado, dadaDeBaja]);
    }

    private static async Task<IReadOnlyList<TipoCultivoDto>> Listar()
    {
        var (cultivos, variedades) = Datos();
        return await new ListarCatalogoCultivosHandler(new RepositorioFake(cultivos, variedades))
            .Handle(new ListarCatalogoCultivosQuery(), default);
    }

    [Fact]
    public async Task Lista_solo_cultivos_activos_ordenados_por_nombre()
    {
        var catalogo = await Listar();
        Assert.Equal(new[] { "Ajo", "Tomate para industria" }, catalogo.Select(c => c.Nombre).ToArray());
    }

    [Fact]
    public async Task Cada_cultivo_trae_sus_variedades_activas()
    {
        var catalogo = await Listar();
        var tomate = catalogo.Single(c => c.Id == 1);
        var ajo = catalogo.Single(c => c.Id == 3);
        Assert.Equal(new[] { "HM 1892", "HM 7883" }, tomate.Variedades.Select(v => v.Nombre).ToArray());
        Assert.Equal(new[] { "Morado INTA" }, ajo.Variedades.Select(v => v.Nombre).ToArray());
    }

    [Fact]
    public async Task La_variedad_informa_si_el_dato_es_propio_o_del_cultivo()
    {
        var tomate = (await Listar()).Single(c => c.Id == 1);
        var hm1892 = tomate.Variedades.Single(v => v.Nombre == "HM 1892");
        var hm7883 = tomate.Variedades.Single(v => v.Nombre == "HM 7883");

        Assert.Equal(115, hm1892.CicloVegetativoDias);
        Assert.True(hm1892.CicloPropio);
        Assert.Equal(91_400m, hm1892.RendimientoTipicoKgHa);
        Assert.True(hm1892.RendimientoPropio);

        Assert.Equal(113, hm7883.CicloVegetativoDias);
        Assert.Equal(7, hm7883.VariacionCicloDias);          // la variación es la del cultivo
        Assert.Equal(89_800m, hm7883.RendimientoTipicoKgHa);  // el rendimiento es el del cultivo
        Assert.False(hm7883.RendimientoPropio);
    }

    [Fact]
    public async Task El_cultivo_informa_riego_y_meses_de_inicio()
    {
        var tomate = (await Listar()).Single(c => c.Id == 1);
        Assert.Equal("Goteo", tomate.RiegoRecomendado);
        Assert.Equal(new[] { 9, 10, 11 }, tomate.MesesInicioValidos.ToArray());
        Assert.Equal("Solanum lycopersicum", tomate.NombreCientifico);
    }
}
