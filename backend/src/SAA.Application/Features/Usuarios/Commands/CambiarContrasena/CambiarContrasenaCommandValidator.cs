using FluentValidation;
using SAA.Application.Common.Validators;

namespace SAA.Application.Features.Usuarios.Commands.CambiarContrasena;

public sealed class CambiarContrasenaCommandValidator : AbstractValidator<CambiarContrasenaCommand>
{
    public CambiarContrasenaCommandValidator()
    {
        RuleFor(x => x.ContrasenaActual).NotEmpty().WithMessage("La contraseña actual es obligatoria.");
        RuleFor(x => x.NuevaContrasena)
            .NotEmpty().WithMessage("La nueva contraseña es obligatoria.")
            .CumplePoliticaContrasena()
            .NotEqual(x => x.ContrasenaActual).WithMessage("La nueva contraseña debe ser distinta de la actual.");
    }
}
