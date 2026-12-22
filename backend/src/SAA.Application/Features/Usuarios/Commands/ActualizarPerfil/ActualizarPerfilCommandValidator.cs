using FluentValidation;
using SAA.Domain.Entities;

namespace SAA.Application.Features.Usuarios.Commands.ActualizarPerfil;

public sealed class ActualizarPerfilCommandValidator : AbstractValidator<ActualizarPerfilCommand>
{
    public ActualizarPerfilCommandValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty().WithMessage("El nombre completo es obligatorio.")
            .MaximumLength(Usuario.LongitudMaximaNombre)
            .WithMessage($"El nombre completo no puede superar los {Usuario.LongitudMaximaNombre} caracteres.");
    }
}
