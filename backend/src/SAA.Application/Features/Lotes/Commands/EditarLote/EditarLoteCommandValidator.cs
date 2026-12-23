using FluentValidation;
using SAA.Application.Features.Lotes.Common;

namespace SAA.Application.Features.Lotes.Commands.EditarLote;

public sealed class EditarLoteCommandValidator : AbstractValidator<EditarLoteCommand>
{
    public EditarLoteCommandValidator()
    {
        RuleFor(x => x.Nombre).EsNombreDeLote();
        RuleFor(x => x.Perimetro).EsPerimetro();
    }
}
