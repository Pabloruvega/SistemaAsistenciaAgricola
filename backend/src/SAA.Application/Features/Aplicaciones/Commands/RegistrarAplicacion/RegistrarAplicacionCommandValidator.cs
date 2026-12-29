using FluentValidation;
using SAA.Domain.Entities;

namespace SAA.Application.Features.Aplicaciones.Commands.RegistrarAplicacion;

/// <summary>HU-15: "si algún campo obligatorio está vacío, el sistema muestra validación de campo requerido".</summary>
public sealed class RegistrarAplicacionCommandValidator : AbstractValidator<RegistrarAplicacionCommand>
{
    public RegistrarAplicacionCommandValidator()
    {
        RuleFor(x => x.ProductoId).Must(id => id > 0).WithMessage("Elegí un producto del catálogo.");
        RuleFor(x => x.Dosis).Must(d => d > 0).WithMessage("La dosis es obligatoria y debe ser mayor que cero.");
        RuleFor(x => x.Unidad).IsInEnum().WithMessage("Elegí la unidad: lts/ha o kg/ha.");
        RuleFor(x => x.FechaAplicacion).Must(f => f != default).WithMessage("La fecha de aplicación es obligatoria.");
        RuleFor(x => x.Observaciones!)
            .MaximumLength(Aplicacion.LongitudMaximaObservaciones)
            .WithMessage($"Las observaciones no pueden superar los {Aplicacion.LongitudMaximaObservaciones} caracteres.");
    }
}
