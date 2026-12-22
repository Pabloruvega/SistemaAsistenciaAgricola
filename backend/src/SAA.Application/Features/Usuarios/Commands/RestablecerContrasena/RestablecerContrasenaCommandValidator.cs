using FluentValidation;
using SAA.Application.Common.Validators;

namespace SAA.Application.Features.Usuarios.Commands.RestablecerContrasena;

public sealed class RestablecerContrasenaCommandValidator : AbstractValidator<RestablecerContrasenaCommand>
{
    public RestablecerContrasenaCommandValidator()
    {
        RuleFor(x => x.Token).NotEmpty().WithMessage("Falta el código del enlace de recuperación.");
        RuleFor(x => x.NuevaContrasena)
            .NotEmpty().WithMessage("La nueva contraseña es obligatoria.")
            .CumplePoliticaContrasena();
    }
}
