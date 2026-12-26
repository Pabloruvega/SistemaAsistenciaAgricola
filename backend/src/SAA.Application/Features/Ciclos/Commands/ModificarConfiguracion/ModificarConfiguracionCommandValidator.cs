using FluentValidation;
using SAA.Application.Features.Ciclos.Common;

namespace SAA.Application.Features.Ciclos.Commands.ModificarConfiguracion;

public sealed class ModificarConfiguracionCommandValidator : AbstractValidator<ModificarConfiguracionCommand>
{
    public ModificarConfiguracionCommandValidator()
    {
        RuleFor(x => x.TipoCultivoId).GreaterThan(0).WithMessage("Hay que elegir un cultivo.");
        RuleFor(x => x.VariedadCultivoId).Must(ReglasCiclo.EsVariedadValida).WithMessage("La variedad no es válida.");
        RuleFor(x => x.Modalidad).IsInEnum().WithMessage("La modalidad de siembra no es válida.");
        RuleFor(x => x.MesEstimadoInicio).InclusiveBetween(1, 12).WithMessage("El mes estimado de inicio debe estar entre 1 y 12.");
        RuleFor(x => x.Riego).IsInEnum().WithMessage("El tipo de riego no es válido.");
        RuleFor(x => x.Marco).NotNull().WithMessage("Falta el marco de plantación.");
        RuleFor(x => x.Marco!.DistanciaEntreSurcosCm).GreaterThan(0).When(x => x.Marco is not null)
            .WithMessage("La distancia entre surcos debe ser mayor que cero.");
        RuleFor(x => x.Marco!.DistanciaEntrePlantasCm).GreaterThan(0).When(x => x.Marco is not null)
            .WithMessage("La distancia entre plantas debe ser mayor que cero.");
        RuleFor(x => x.Marco!.HilerasPorBordo).GreaterThan(0).When(x => x.Marco is not null)
            .WithMessage("Debe haber al menos una hilera por bordo.");
        RuleFor(x => x.Marco!.LineasCintaPorBordo).InclusiveBetween(0, 2).When(x => x.Marco is not null)
            .WithMessage("Las líneas de cinta por bordo deben ser 0, 1 o 2.");
    }
}
