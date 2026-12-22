using FluentValidation;

namespace SAA.Application.Features.Usuarios.Commands.ActivarCuenta;

public sealed class ActivarCuentaCommandValidator : AbstractValidator<ActivarCuentaCommand>
{
    public ActivarCuentaCommandValidator()
    {
        RuleFor(x => x.Token).NotEmpty().WithMessage("Falta el código del enlace de activación.");
    }
}
