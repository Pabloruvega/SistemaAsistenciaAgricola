using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Policies;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.Entities;

public class LoteTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 23, 10, 0, 0, TimeSpan.Zero);
    private static readonly Perimetro Cuadrado = Perimetro.Crear(
        [(-31.5000, -68.5000), (-31.5000, -68.4990), (-31.5009, -68.4990), (-31.5009, -68.5000)]);
    private const int Dueno = 7;

    private static Lote NuevoLote() => Lote.Crear("  Lote Norte ", Cuadrado, 1.234567m, Dueno, Ahora);

    [Fact]
    public void Quien_crea_el_lote_queda_como_propietario()
    {
        var lote = NuevoLote();

        Assert.Equal("Lote Norte", lote.Nombre);
        Assert.True(lote.EstaActivo);
        Assert.Equal(1.2346m, lote.SuperficieHectareas); // redondeado a 4 decimales
        var acceso = Assert.Single(lote.Accesos);
        Assert.Equal((Dueno, NivelAcceso.Propietario, Dueno), (acceso.UsuarioId, acceso.Nivel, acceso.OtorgadoPorId));
        Assert.True(acceso.EsPropietario());
    }

    [Fact]
    public void Nombre_y_superficie_son_obligatorios()
    {
        Assert.Throws<DomainRuleException>(() => Lote.Crear(" ", Cuadrado, 1m, Dueno, Ahora));
        Assert.Throws<DomainRuleException>(() => Lote.Crear(new string('x', 151), Cuadrado, 1m, Dueno, Ahora));
        Assert.Throws<DomainRuleException>(() => Lote.Crear("Lote", Cuadrado, 0m, Dueno, Ahora));
    }

    [Fact]
    public void Cambiar_el_perimetro_cambia_la_superficie()
    {
        var lote = NuevoLote();
        var otro = Perimetro.Crear([(-31.50, -68.50), (-31.50, -68.48), (-31.52, -68.49)]);

        lote.ActualizarPerimetro(otro, 20m, Ahora.AddHours(1));

        Assert.Equal(otro, lote.Perimetro);
        Assert.Equal(20m, lote.SuperficieHectareas);
        Assert.Equal(Ahora.AddHours(1), lote.ActualizadoEn);
    }

    [Fact]
    public void Un_lote_eliminado_no_se_puede_modificar_ni_eliminar_de_nuevo()
    {
        var lote = NuevoLote();
        lote.Desactivar(Ahora);

        Assert.False(lote.EstaActivo);
        Assert.Throws<DomainRuleException>(() => lote.CambiarNombre("Otro", Ahora));
        Assert.Throws<DomainRuleException>(() => lote.Desactivar(Ahora));
        Assert.NotNull(lote.AccesoDe(Dueno)); // el acceso se conserva para el historial
    }

    [Fact]
    public void Ubicacion_vacia_se_guarda_como_null_y_respeta_largos()
    {
        var lote = NuevoLote();
        lote.ActualizarUbicacion("70", "San Juan", " ", null, null, "Pocito", Ahora);

        Assert.Equal(("70", "San Juan", (string?)null, "Pocito"),
            (lote.ProvinciaCodigo, lote.ProvinciaNombre, lote.DepartamentoCodigo, lote.LocalidadNombre));
        Assert.Throws<DomainRuleException>(() =>
            lote.ActualizarUbicacion(new string('9', 11), null, null, null, null, null, Ahora));
    }

    [Theory]
    //          rol                               tieneAcceso  ver    editar eliminar
    [InlineData(NombresRol.SuperAdministrador,    false,       true,  true,  true)]
    [InlineData(NombresRol.Administrador,         false,       true,  false, false)]
    [InlineData(NombresRol.Productor,             true,        true,  true,  true)]   // propietario
    [InlineData(NombresRol.Productor,             false,       false, false, false)]
    [InlineData(NombresRol.IngenieroAgronomo,     false,       false, false, false)]
    public void Politica_de_acceso(string rol, bool esElDueno, bool ver, bool editar, bool eliminar)
    {
        var lote = NuevoLote();
        var usuario = esElDueno ? Dueno : 99;

        Assert.Equal(ver, PoliticaAccesoLote.PuedeVer(rol, lote, usuario));
        Assert.Equal(editar, PoliticaAccesoLote.PuedeEditar(rol, lote, usuario));
        Assert.Equal(eliminar, PoliticaAccesoLote.PuedeEliminar(rol, lote, usuario));
    }

    [Theory]
    [InlineData(NombresRol.Productor, true)]
    [InlineData(NombresRol.IngenieroAgronomo, true)]
    [InlineData(NombresRol.SuperAdministrador, true)]
    [InlineData(NombresRol.Administrador, false)]
    public void Solo_productor_ingeniero_y_super_admin_crean_lotes(string rol, bool puede)
    {
        Assert.Equal(puede, PoliticaAccesoLote.PuedeCrear(rol));
    }
}
