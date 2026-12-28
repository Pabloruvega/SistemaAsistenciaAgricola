using FluentValidation;
using SAA.Domain.Entities;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Productos.Common;

/// <summary>Validación de forma compartida por alta y edición (el dominio vuelve a comprobarlo).</summary>
internal static class ReglasProducto
{
    public static void NombreComercial<T>(IRuleBuilder<T, string> regla) => regla
        .NotEmpty().WithMessage("El nombre comercial es obligatorio.")
        .MaximumLength(ProductoCatalogo.LongitudMaximaNombre)
        .WithMessage($"El nombre comercial no puede superar los {ProductoCatalogo.LongitudMaximaNombre} caracteres.");

    public static void Tipo<T>(IRuleBuilder<T, TipoProducto> regla) => regla
        .IsInEnum().WithMessage("Elegí un tipo: fertilizante, herbicida, fungicida, insecticida u otro.");

    public static void Unidad<T>(IRuleBuilder<T, UnidadMedida> regla) => regla
        .IsInEnum().WithMessage("Elegí la unidad por defecto: litros por hectárea o kilos por hectárea.");
}
