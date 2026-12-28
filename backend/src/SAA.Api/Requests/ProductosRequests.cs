using SAA.Domain.Enums;

namespace SAA.Api.Requests;

/// <summary>Alta y edición de un producto del catálogo. Tipo y unidad viajan como texto: "Herbicida", "LitrosPorHectarea".</summary>
public sealed record ProductoRequest(string NombreComercial, TipoProducto Tipo, UnidadMedida UnidadPorDefecto);

/// <summary>Activo: false desactiva el producto, true lo reactiva.</summary>
public sealed record CambiarEstadoProductoRequest(bool Activo);
