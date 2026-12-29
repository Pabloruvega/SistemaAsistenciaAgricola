using SAA.Domain.Enums;

namespace SAA.Application.Features.Aplicaciones.Common;

/// <summary>Producto y Tipo se copian del catálogo para mostrarlos sin otra consulta.</summary>
public sealed record AplicacionDto(
    int Id,
    int ProductoId,
    string Producto,
    TipoProducto TipoProducto,
    decimal Dosis,
    UnidadMedida Unidad,
    DateOnly FechaAplicacion,
    string? Observaciones,
    string RegistradaPor,
    DateTimeOffset CreadoEn);
