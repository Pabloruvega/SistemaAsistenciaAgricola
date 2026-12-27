using FluentValidation;

namespace SAA.Application.Features.Clima.Queries.ObtenerPronosticoLote;

public sealed class ObtenerPronosticoLoteQueryValidator : AbstractValidator<ObtenerPronosticoLoteQuery>
{
    public ObtenerPronosticoLoteQueryValidator()
    {
        RuleFor(x => x.Dias).InclusiveBetween(1, 5).WithMessage("Se pueden pedir entre 1 y 5 días.");
    }
}
