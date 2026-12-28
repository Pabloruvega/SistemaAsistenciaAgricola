using FluentValidation;

namespace SAA.Application.Features.Clima.Commands.ActualizarMisPreferencias;

public sealed class ActualizarMisPreferenciasCommandValidator : AbstractValidator<ActualizarMisPreferenciasCommand>
{
    public ActualizarMisPreferenciasCommandValidator()
    {
        RuleFor(x => x.Preferencias).NotNull().WithMessage("Faltan las preferencias.")
            .Must(p => p is null || p.Count > 0).WithMessage("Indicá al menos un tipo de alerta.")
            .Must(p => p is null || p.Select(x => x.Evento).Distinct().Count() == p.Count)
            .WithMessage("Un tipo de alerta aparece repetido.")
            .Must(p => p is null || p.All(x => Enum.IsDefined(x.Evento)))
            .WithMessage("Hay un tipo de alerta que no existe.");
    }
}
