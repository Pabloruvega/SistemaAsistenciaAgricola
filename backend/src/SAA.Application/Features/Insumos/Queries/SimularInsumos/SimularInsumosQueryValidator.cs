using FluentValidation;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Insumos.Queries.SimularInsumos;

/// <summary>
/// Validación de la forma de los datos (400). Los rangos técnicos que dependen del negocio
/// los sigue controlando el dominio (MarcoPlantacion, CalculadoraInsumos → 422).
/// </summary>
public sealed class SimularInsumosQueryValidator : AbstractValidator<SimularInsumosQuery>
{
    public SimularInsumosQueryValidator()
    {
        RuleFor(x => x.TipoCultivoId).GreaterThan(0).WithMessage("Hay que elegir un cultivo.");
        RuleFor(x => x.SuperficieHa).GreaterThan(0).WithMessage("La superficie debe ser mayor que cero.");
        RuleFor(x => x.Modalidad).IsInEnum().WithMessage("La modalidad de siembra no es válida.");
        RuleFor(x => x.Riego).IsInEnum().WithMessage("El tipo de riego no es válido.");
        RuleFor(x => x.DistanciaEntreSurcosCm).GreaterThan(0).WithMessage("La distancia entre surcos debe ser mayor que cero.");
        RuleFor(x => x.DistanciaEntrePlantasCm).GreaterThan(0).WithMessage("La distancia entre plantas debe ser mayor que cero.");
        RuleFor(x => x.HilerasPorBordo).GreaterThan(0).WithMessage("Debe haber al menos una hilera por bordo.");
        RuleFor(x => x.LineasCintaPorBordo).InclusiveBetween(1, 2)
            .When(x => x.Riego == TipoRiego.Goteo)
            .WithMessage("Con riego por goteo, las líneas de cinta por bordo deben ser 1 o 2.");
    }
}
