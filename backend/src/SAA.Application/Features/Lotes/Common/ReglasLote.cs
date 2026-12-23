using FluentValidation;
using SAA.Domain.Entities;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Lotes.Common;

/// <summary>
/// Validaciones de forma compartidas por crear y editar (→ 400 con el error en el campo).
/// Las reglas geométricas (líneas cruzadas, puntos alineados) son del dominio (→ 422).
/// </summary>
public static class ReglasLote
{
    public static IRuleBuilderOptions<T, string> EsNombreDeLote<T>(this IRuleBuilder<T, string> regla) =>
        regla
            .NotEmpty().WithMessage("El nombre del lote es obligatorio.")
            .MaximumLength(Lote.LongitudMaximaNombre)
            .WithMessage($"El nombre del lote no puede superar los {Lote.LongitudMaximaNombre} caracteres.");

    public static IRuleBuilderOptions<T, IReadOnlyList<PuntoDto>> EsPerimetro<T>(this IRuleBuilder<T, IReadOnlyList<PuntoDto>> regla) =>
        regla
            .NotNull().WithMessage("El perímetro es obligatorio.")
            .Must(p => p is not null && p.Count >= Perimetro.MinimoVertices)
            .WithMessage($"El perímetro necesita al menos {Perimetro.MinimoVertices} puntos.")
            .Must(p => p is null || p.Count <= Perimetro.MaximoVertices + 1) // +1: puede venir cerrado
            .WithMessage($"El perímetro no puede tener más de {Perimetro.MaximoVertices} puntos.")
            .Must(p => p is null || p.All(c => c is not null && c.Latitud is >= -90 and <= 90 && c.Longitud is >= -180 and <= 180))
            .WithMessage("Hay puntos con coordenadas fuera de rango (latitud entre -90 y 90, longitud entre -180 y 180).");
}
