using Microsoft.EntityFrameworkCore;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.ValueObjects;
using SAA.Infrastructure.Persistence;
using SAA.Infrastructure.Persistence.Configurations;

namespace SAA.Infrastructure.Services;

/// <summary>
/// RNF03: superficie con PostGIS, como define el TFT: ST_Area(geometría::geography) / 10000.
/// El cast a geography hace que el área se mida sobre el elipsoide terrestre, en metros cuadrados;
/// dividir por 10.000 la pasa a hectáreas. Se redondea a 4 decimales, como la columna area_hectares.
///
/// El WKT viaja como parámetro (la interpolación de SqlQuery lo parametriza): no hay riesgo de inyección SQL.
/// </summary>
public class CalculadoraSuperficiePostGis(SaaDbContext context) : ICalculadoraSuperficie
{
    public async Task<decimal> CalcularHectareasAsync(Perimetro perimetro, CancellationToken ct = default)
    {
        var wkt = ConversionPerimetro.AWkt(perimetro);
        return await context.Database
            .SqlQuery<decimal>($"""
                SELECT ROUND((ST_Area(ST_GeomFromText({wkt}, 4326)::geography) / 10000)::numeric, 4) AS "Value"
                """)
            .SingleAsync(ct);
    }
}
