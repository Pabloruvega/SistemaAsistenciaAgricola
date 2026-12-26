using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Ciclos.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Ciclos.Commands.IniciarCiclo;

public sealed class IniciarCicloHandler(
    ILoteRepositorio lotes,
    ICicloProductivoRepositorio ciclos,
    ITipoCultivoRepositorio catalogo,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<IniciarCicloCommand, CicloDto>
{
    public async Task<CicloDto> Handle(IniciarCicloCommand command, CancellationToken ct)
    {
        var lote = await ContextoCiclo.ObtenerLoteAsync(lotes, command.LoteId, command.UsuarioId, command.Rol, paraEditar: true, ct);
        var ciclo = await ciclos.ObtenerActivoDeLoteAsync(lote.Id, ct)
            ?? throw new NotFoundException(nameof(CicloProductivo), lote.Id);
        var (cultivo, variedad) = await ContextoCiclo.ObtenerCultivoAsync(
            catalogo, ciclo.Configuracion.TipoCultivoId, ciclo.Configuracion.VariedadCultivoId, ct);

        var ahora = reloj.AhoraUtc;
        ciclo.Iniciar(command.FechaSiembra, lote, cultivo, variedad, ahora);

        await auditoria.AgregarAsync(RegistroAuditoria.Crear(
            AccionAuditoria.CicloIniciado, command.UsuarioId, nameof(CicloProductivo), ciclo.Id, ahora,
            DetallesAuditoria.Json(new
            {
                loteId = lote.Id,
                fechaSiembra = command.FechaSiembra.ToString("yyyy-MM-dd"),
                fechaEstimadaCosecha = ciclo.FechaEstimadaCosecha?.ToString("yyyy-MM-dd")
            })), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return MapeoCiclo.ADto(ciclo, lote, cultivo, variedad, command.UsuarioId, command.Rol);
    }
}
