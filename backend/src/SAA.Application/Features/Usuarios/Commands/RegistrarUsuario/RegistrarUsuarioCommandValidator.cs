using FluentValidation;
using SAA.Application.Common.Validators;
using SAA.Domain.Constants;
using SAA.Domain.Entities;

namespace SAA.Application.Features.Usuarios.Commands.RegistrarUsuario;

/// <summary>HU-01: "si algún campo obligatorio está vacío, el sistema muestra un mensaje de validación".</summary>
public sealed class RegistrarUsuarioCommandValidator : AbstractValidator<RegistrarUsuarioCommand>
{
    public RegistrarUsuarioCommandValidator()
    {
        RuleFor(x => x.NombreCompleto)
            .NotEmpty().WithMessage("El nombre completo es obligatorio.")
            .MaximumLength(Usuario.LongitudMaximaNombre)
            .WithMessage($"El nombre completo no puede superar los {Usuario.LongitudMaximaNombre} caracteres.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("El correo electrónico es obligatorio.")
            .EsEmailValido();

        RuleFor(x => x.Contrasena)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .CumplePoliticaContrasena();

        // Nadie puede crear un Super Administrador desde la API: el único sale de la configuración
        RuleFor(x => x.Rol)
            .Must(rol => NombresRol.AsignablesPorAdministrador.Contains(rol))
            .WithMessage($"El rol debe ser uno de: {string.Join(", ", NombresRol.AsignablesPorAdministrador)}.");
    }
}
