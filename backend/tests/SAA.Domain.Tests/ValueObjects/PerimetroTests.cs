using SAA.Domain.Exceptions;
using SAA.Domain.ValueObjects;

namespace SAA.Domain.Tests.ValueObjects;

/// <summary>HU-05: un perímetro inválido (líneas cruzadas) se rechaza.</summary>
public class PerimetroTests
{
    // Un cuadrado chico en San Juan (unos 100 m de lado)
    private static readonly (double, double)[] Cuadrado =
    [
        (-31.5000, -68.5000),
        (-31.5000, -68.4990),
        (-31.5009, -68.4990),
        (-31.5009, -68.5000),
    ];

    [Fact]
    public void Acepta_un_poligono_simple()
    {
        var p = Perimetro.Crear(Cuadrado);
        Assert.Equal(4, p.Vertices.Count);
    }

    [Fact]
    public void Si_viene_cerrado_quita_el_punto_repetido_del_final()
    {
        var p = Perimetro.Crear([.. Cuadrado, Cuadrado[0]]);
        Assert.Equal(4, p.Vertices.Count);
    }

    [Fact]
    public void Quita_puntos_consecutivos_repetidos()
    {
        var p = Perimetro.Crear([Cuadrado[0], Cuadrado[1], Cuadrado[1], Cuadrado[2], Cuadrado[3]]);
        Assert.Equal(4, p.Vertices.Count);
    }

    [Fact]
    public void Rechaza_menos_de_tres_puntos()
    {
        Assert.Throws<DomainRuleException>(() => Perimetro.Crear(Cuadrado.Take(2)));
    }

    [Fact]
    public void Rechaza_lineas_cruzadas_en_forma_de_moño()
    {
        // Mismos 4 puntos pero en orden 0-2-1-3: los lados se cruzan en el centro
        Assert.Throws<DomainRuleException>(() =>
            Perimetro.Crear([Cuadrado[0], Cuadrado[2], Cuadrado[1], Cuadrado[3]]));
    }

    [Fact]
    public void Rechaza_un_vertice_apoyado_sobre_otro_lado()
    {
        // El quinto punto cae justo sobre el primer lado
        (double, double)[] puntos = [.. Cuadrado, (-31.5000, -68.4995)];
        Assert.Throws<DomainRuleException>(() => Perimetro.Crear(puntos));
    }

    [Fact]
    public void Rechaza_puntos_alineados()
    {
        Assert.Throws<DomainRuleException>(() =>
            Perimetro.Crear([(-31.5, -68.5), (-31.5, -68.4), (-31.5, -68.3)]));
    }

    [Fact]
    public void Rechaza_pasar_dos_veces_por_el_mismo_punto()
    {
        Assert.Throws<DomainRuleException>(() =>
            Perimetro.Crear([Cuadrado[0], Cuadrado[1], Cuadrado[2], Cuadrado[0], Cuadrado[3]]));
    }

    [Theory]
    [InlineData(-91, -68)]
    [InlineData(91, -68)]
    [InlineData(-31, -181)]
    [InlineData(-31, 181)]
    public void Rechaza_coordenadas_fuera_de_rango(double lat, double lon)
    {
        Assert.Throws<DomainRuleException>(() => Coordenada.Crear(lat, lon));
    }

    [Fact]
    public void Acepta_un_poligono_concavo()
    {
        // Forma de "L": cóncavo pero sin cruces
        var p = Perimetro.Crear([(0.0, 0.0), (0.0, 2.0), (1.0, 2.0), (1.0, 1.0), (2.0, 1.0), (2.0, 0.0)]);
        Assert.Equal(6, p.Vertices.Count);
    }

    [Fact]
    public void Dos_perimetros_con_los_mismos_puntos_son_iguales()
    {
        Assert.Equal(Perimetro.Crear(Cuadrado), Perimetro.Crear(Cuadrado));
        Assert.NotEqual(Perimetro.Crear(Cuadrado), Perimetro.Crear(Cuadrado.Reverse()));
    }
}
