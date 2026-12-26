using FluentValidation;

namespace SAA.Application.Features.Ciclos.Commands.IniciarCiclo;

/// <summary>Solo la forma: que la fecha haya llegado. Que no sea futura lo decide el dominio (→ 422).</summary>
public sealed class IniciarCicloCommandValidator : AbstractValidator<IniciarCicloCommand>
{
    public IniciarCicloCommandValidator()
    {
        RuleFor(x => x.FechaSiembra).Must(f => f != default).WithMessage("La fecha de siembra es obligatoria.");
    }
}
