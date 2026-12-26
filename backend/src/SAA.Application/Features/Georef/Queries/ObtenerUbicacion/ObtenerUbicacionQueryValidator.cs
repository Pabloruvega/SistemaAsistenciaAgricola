using FluentValidation;

namespace SAA.Application.Features.Georef.Queries.ObtenerUbicacion;

public sealed class ObtenerUbicacionQueryValidator : AbstractValidator<ObtenerUbicacionQuery>
{
    public ObtenerUbicacionQueryValidator()
    {
        RuleFor(x => x.Latitud).InclusiveBetween(-90, 90).WithMessage("La latitud debe estar entre -90 y 90.");
        RuleFor(x => x.Longitud).InclusiveBetween(-180, 180).WithMessage("La longitud debe estar entre -180 y 180.");
    }
}
