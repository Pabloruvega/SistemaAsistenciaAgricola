using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Ciclos.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Ciclos.Commands.PlanificarCiclo;

/// <summary>
/// Orquesta: permisos sobre el lote → un solo ciclo activo por lote (409) → cultivo y variedad del
/// catálogo → el dominio crea el ciclo con la configuración precargada → bitácora → una transacción.
/// </summary>
public sealed class PlanificarCicloHandler(
    ILoteRepositorio lotes,
    ICicloProductivoRepositorio ciclos,
    ITipoCultivoRepositorio catalogo,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PlanificarCicloCommand, CicloDto>
{
    public async Task<CicloDto> Handle(PlanificarCicloCommand command, CancellationToken ct)
    {
        var lote = await ContextoCiclo.ObtenerLoteAsync(lotes, command.LoteId, command.UsuarioId, command.Rol, paraEditar: true, ct);

        if (await ciclos.ObtenerActivoDeLoteAsync(lote.Id, ct) is not null)
            throw new ConflictoException("El lote ya tiene un ciclo productivo planificado o en curso.");

        var (cultivo, variedad) = await ContextoCiclo.ObtenerCultivoAsync(
            catalogo, command.TipoCultivoId, command.VariedadCultivoId, ct);

        var ahora = reloj.AhoraUtc;
        var ciclo = CicloProductivo.Planificar(
            lote, cultivo, variedad, command.Modalidad, command.MesEstimadoInicio,
            MapeoCiclo.AMarco(command.Marco), command.Riego, command.UsuarioId, ahora);

        await ciclos.AgregarAsync(ciclo, ct);
        await auditoria.AgregarAsync(RegistroAuditoria.CrearSobreEntidadNueva(
            AccionAuditoria.CicloPlanificado, command.UsuarioId, ciclo, ahora,
            DetallesAuditoria.Json(new
            {
                loteId = lote.Id,
                cultivo = cultivo.Nombre,
                variedad = variedad?.Nombre,
                mesEstimadoInicio = command.MesEstimadoInicio
            })), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return MapeoCiclo.ADto(ciclo, lote, cultivo, variedad, command.UsuarioId, command.Rol);
    }
}
