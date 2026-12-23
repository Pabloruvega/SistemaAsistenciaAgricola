using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Lotes.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;
using SAA.Domain.Policies;

namespace SAA.Application.Features.Lotes.Commands.CrearLote;

/// <summary>
/// RF05: valida el perímetro (dominio), calcula la superficie (PostGIS), crea el lote con su
/// acceso de propietario y registra la acción en la bitácora, todo en una transacción.
/// </summary>
public sealed class CrearLoteHandler(
    ILoteRepositorio lotes,
    ICalculadoraSuperficie calculadora,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CrearLoteCommand, LoteDto>
{
    public async Task<LoteDto> Handle(CrearLoteCommand command, CancellationToken ct)
    {
        if (!PoliticaAccesoLote.PuedeCrear(command.Rol))
            throw new ProhibidoException("Tu rol no permite crear lotes.");

        var ahora = reloj.AhoraUtc;
        var perimetro = MapeoLote.APerimetro(command.Perimetro);       // líneas cruzadas → 422
        var hectareas = await calculadora.CalcularHectareasAsync(perimetro, ct);

        var lote = Lote.Crear(command.Nombre, perimetro, hectareas, command.UsuarioId, ahora);
        if (command.Ubicacion is { } u)
            lote.ActualizarUbicacion(u.ProvinciaCodigo, u.ProvinciaNombre, u.DepartamentoCodigo,
                u.DepartamentoNombre, u.MunicipioNombre, u.LocalidadNombre, ahora);

        await lotes.AgregarAsync(lote, ct);
        await auditoria.AgregarAsync(RegistroAuditoria.CrearSobreEntidadNueva(
            AccionAuditoria.LoteCreado, command.UsuarioId, lote, ahora,
            DetallesAuditoria.Json(new { nombre = lote.Nombre, hectareas = lote.SuperficieHectareas })), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return LoteDto.Desde(lote, command.UsuarioId, command.Rol);
    }
}
