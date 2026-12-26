using SAA.Application.Features.Georef.Queries.ListarLocalidades;
using SAA.Application.Features.Georef.Queries.ObtenerUbicacion;

namespace SAA.Application.Tests.Georef;

/// <summary>Validaciones de las consultas a Georef (lo que llega al adaptador ya es válido).</summary>
public class GeorefTests
{
    [Theory]
    [InlineData(-31.5, -68.5, true)]
    [InlineData(-91, -68.5, false)]
    [InlineData(-31.5, 181, false)]
    public void Ubicacion_exige_coordenadas_en_rango(double lat, double lon, bool valido)
    {
        Assert.Equal(valido, new ObtenerUbicacionQueryValidator().Validate(new ObtenerUbicacionQuery(lat, lon)).IsValid);
    }

    [Theory]
    [InlineData("70084", true)]
    [InlineData("", false)]
    [InlineData("70084&max=99999", false)] // nada que no sea un código numérico llega a la URL de Georef
    [InlineData("123456789012345678901", false)]
    public void Localidades_exige_un_codigo_de_departamento_numerico(string id, bool valido)
    {
        Assert.Equal(valido, new ListarLocalidadesQueryValidator().Validate(new ListarLocalidadesQuery(id)).IsValid);
    }
}
