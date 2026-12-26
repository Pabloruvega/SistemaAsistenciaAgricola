using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Ciclos.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Ciclos.Commands.ModificarConfiguracion;

public sealed class ModificarConfiguracionHandler(
    ILoteRepositorio lotes,
    ICicloProductivoRepositorio ciclos,
    ITipoCultivoRepositorio catalogo,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ModificarConfiguracionCommand, CicloDto>
{
    public async Task<CicloDto> Handle(ModificarConfiguracionCommand command, CancellationToken ct)
    {
        var lote = await ContextoCiclo.ObtenerLoteAsync(lotes, command.LoteId, command.UsuarioId, command.Rol, paraEditar: true, ct);
        var ciclo = await ciclos.ObtenerActivoDeLoteAsync(lote.Id, ct)
            ?? throw new NotFoundException(nameof(CicloProductivo), lote.Id);

        var (cultivo, variedad) = await ContextoCiclo.ObtenerCultivoAsync(
            catalogo, command.TipoCultivoId, command.VariedadCultivoId, ct);

        var ahora = reloj.AhoraUtc;
        var anterior = ciclo.Configuracion;
        var cultivoAnteriorId = anterior.TipoCultivoId;
        var variedadAnteriorId = anterior.VariedadCultivoId;

        ciclo.CambiarConfiguracion(lote, cultivo, variedad, command.Modalidad, command.MesEstimadoInicio,
            MapeoCiclo.AMarco(command.Marco)!, command.Riego, ahora);

        await auditoria.AgregarAsync(RegistroAuditoria.Crear(
            AccionAuditoria.ConfiguracionCultivoModificada, command.UsuarioId, nameof(CicloProductivo), ciclo.Id, ahora,
            DetallesAuditoria.Json(new
            {
                loteId = lote.Id,
                cultivoAnteriorId,
                cultivoNuevoId = cultivo.Id,
                variedadAnteriorId,
                variedadNuevaId = variedad?.Id
            })), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return MapeoCiclo.ADto(ciclo, lote, cultivo, variedad, command.UsuarioId, command.Rol);
    }
}
