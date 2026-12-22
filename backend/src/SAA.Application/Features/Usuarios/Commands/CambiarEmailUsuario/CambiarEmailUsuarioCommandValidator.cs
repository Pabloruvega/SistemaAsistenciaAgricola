using FluentValidation;
using SAA.Application.Common.Validators;

namespace SAA.Application.Features.Usuarios.Commands.CambiarEmailUsuario;

public sealed class CambiarEmailUsuarioCommandValidator : AbstractValidator<CambiarEmailUsuarioCommand>
{
    public CambiarEmailUsuarioCommandValidator()
    {
        RuleFor(x => x.NuevoEmail)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EsEmailValido();
    }
}
