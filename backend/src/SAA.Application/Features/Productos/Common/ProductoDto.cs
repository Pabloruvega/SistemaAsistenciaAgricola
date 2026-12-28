using SAA.Domain.Entities;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Productos.Common;

public sealed record ProductoDto(int Id, string NombreComercial, TipoProducto Tipo, UnidadMedida UnidadPorDefecto, bool Activo, DateTimeOffset CreadoEn)
{
    public static ProductoDto Desde(ProductoCatalogo p) => new(p.Id, p.NombreComercial, p.Tipo, p.UnidadPorDefecto, p.Activo, p.CreadoEn);
}
