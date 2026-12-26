using FluentValidation;

namespace SAA.Application.Features.Georef.Queries.ListarLocalidades;

public sealed class ListarLocalidadesQueryValidator : AbstractValidator<ListarLocalidadesQuery>
{
    public ListarLocalidadesQueryValidator()
    {
        // Los códigos de departamento del INDEC son numéricos (por ejemplo, "70084"); el límite es el de la columna
        RuleFor(x => x.DepartamentoId)
            .NotEmpty().WithMessage("El departamento es obligatorio.")
            .MaximumLength(20).WithMessage("El código de departamento no puede superar los 20 caracteres.")
            .Must(id => id is not null && id.All(char.IsAsciiDigit)).WithMessage("El código de departamento solo puede tener números.");
    }
}
