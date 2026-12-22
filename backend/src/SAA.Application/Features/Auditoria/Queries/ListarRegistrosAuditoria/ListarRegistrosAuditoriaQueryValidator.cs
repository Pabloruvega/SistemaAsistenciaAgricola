using FluentValidation;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Auditoria.Queries.ListarRegistrosAuditoria;

public sealed class ListarRegistrosAuditoriaQueryValidator : AbstractValidator<ListarRegistrosAuditoriaQuery>
{
    public const int TamanoMaximoPagina = 100;

    public ListarRegistrosAuditoriaQueryValidator()
    {
        RuleFor(x => x.Pagina)
            .GreaterThan(0).WithMessage("La página debe ser mayor que cero.");

        RuleFor(x => x.TamanoPagina)
            .InclusiveBetween(1, TamanoMaximoPagina)
            .WithMessage($"El tamaño de página debe estar entre 1 y {TamanoMaximoPagina}.");

        RuleFor(x => x.Accion)
            // Se compara contra los nombres exactos: Enum.TryParse también aceptaría números como "3"
            .Must(a => a is null || Enum.GetNames<AccionAuditoria>().Contains(a))
            .WithMessage("La acción indicada no existe.");
    }
}
