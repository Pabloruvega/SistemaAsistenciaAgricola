using FluentValidation;
using SAA.Application.Features.Productos.Common;

namespace SAA.Application.Features.Productos.Commands.EditarProducto;

public sealed class EditarProductoCommandValidator : AbstractValidator<EditarProductoCommand>
{
    public EditarProductoCommandValidator()
    {
        ReglasProducto.NombreComercial(RuleFor(x => x.NombreComercial));
        ReglasProducto.Tipo(RuleFor(x => x.Tipo));
        ReglasProducto.Unidad(RuleFor(x => x.UnidadPorDefecto));
    }
}
