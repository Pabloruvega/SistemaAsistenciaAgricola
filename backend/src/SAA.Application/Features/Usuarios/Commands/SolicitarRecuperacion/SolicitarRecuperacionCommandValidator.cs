using FluentValidation;
using SAA.Application.Common.Validators;

namespace SAA.Application.Features.Usuarios.Commands.SolicitarRecuperacion;

public sealed class SolicitarRecuperacionCommandValidator : AbstractValidator<SolicitarRecuperacionCommand>
{
    public SolicitarRecuperacionCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EsEmailValido();
    }
}
