using FluentValidation;

namespace SAA.Application.Features.Usuarios.Commands.IniciarSesion;

/// <summary>
/// Solo se valida que vengan los datos. El formato del correo NO se valida acá:
/// un correo mal escrito se trata igual que uno inexistente (mensaje genérico, RF02).
/// </summary>
public sealed class IniciarSesionCommandValidator : AbstractValidator<IniciarSesionCommand>
{
    public IniciarSesionCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithMessage("El correo electrónico es obligatorio.");
        RuleFor(x => x.Contrasena).NotEmpty().WithMessage("La contraseña es obligatoria.");
    }
}
