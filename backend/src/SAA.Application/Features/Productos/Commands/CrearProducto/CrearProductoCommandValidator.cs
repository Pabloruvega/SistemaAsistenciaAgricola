using FluentValidation;
using SAA.Application.Features.Productos.Common;

namespace SAA.Application.Features.Productos.Commands.CrearProducto;

public sealed class CrearProductoCommandValidator : AbstractValidator<CrearProductoCommand>
{
    public CrearProductoCommandValidator()
    {
        ReglasProducto.NombreComercial(RuleFor(x => x.NombreComercial));
        ReglasProducto.Tipo(RuleFor(x => x.Tipo));
        ReglasProducto.Unidad(RuleFor(x => x.UnidadPorDefecto));
    }
}
