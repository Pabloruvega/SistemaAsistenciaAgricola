using FluentValidation;
using SAA.Application.Features.Lotes.Common;

namespace SAA.Application.Features.Lotes.Commands.CrearLote;

public sealed class CrearLoteCommandValidator : AbstractValidator<CrearLoteCommand>
{
    public CrearLoteCommandValidator()
    {
        RuleFor(x => x.Nombre).EsNombreDeLote();
        RuleFor(x => x.Perimetro).EsPerimetro();
    }
}
