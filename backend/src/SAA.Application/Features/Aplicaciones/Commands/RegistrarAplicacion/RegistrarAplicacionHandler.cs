using MediatR;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Aplicaciones.Common;
using SAA.Application.Features.Ciclos.Common;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Aplicaciones.Commands.RegistrarAplicacion;

/// <summary>
/// Lote sin acceso → 404; solo lectura → 403; sin ciclo activo o producto inexistente → 404;
/// producto desactivado, fecha futura o dosis inválida → 422 (reglas del dominio).
/// </summary>
public sealed class RegistrarAplicacionHandler(
    ILoteRepositorio lotes,
    ICicloProductivoRepositorio ciclos,
    IAplicacionRepositorio aplicaciones,
    IProductoCatalogoRepositorio productos,
    IUsuarioRepositorio usuarios,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegistrarAplicacionCommand, AplicacionDto>
{
    public async Task<AplicacionDto> Handle(RegistrarAplicacionCommand command, CancellationToken ct)
    {
        var lote = await ContextoCiclo.ObtenerLoteAsync(lotes, command.LoteId, command.UsuarioId, command.Rol, paraEditar: true, ct);
        var ciclo = await ciclos.ObtenerActivoDeLoteAsync(lote.Id, ct)
            ?? throw new NotFoundException(nameof(CicloProductivo), lote.Id);
        var producto = await productos.ObtenerPorIdAsync(command.ProductoId, ct)
            ?? throw new NotFoundException(nameof(ProductoCatalogo), command.ProductoId);

        var aplicacion = Aplicacion.Registrar(ciclo, producto, command.Dosis, command.Unidad, command.FechaAplicacion,
            command.Observaciones, command.UsuarioId, reloj.AhoraUtc);
        await aplicaciones.AgregarAsync(aplicacion, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return (await MapeoAplicacion.ADtosAsync([aplicacion], productos, usuarios, ct))[0];
    }
}
