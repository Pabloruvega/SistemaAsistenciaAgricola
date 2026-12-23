using MediatR;
using SAA.Application.Common.Auditoria;
using SAA.Application.Common.Exceptions;
using SAA.Application.Contracts.Infrastructure;
using SAA.Application.Features.Lotes.Common;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.Policies;

namespace SAA.Application.Features.Lotes.Commands.EditarLote;

/// <summary>
/// RF06. Un lote que el usuario no puede ver responde 404 (no se revela que existe);
/// si puede verlo pero no editarlo, 403.
/// </summary>
public sealed class EditarLoteHandler(
    ILoteRepositorio lotes,
    ICalculadoraSuperficie calculadora,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<EditarLoteCommand, LoteDto>
{
    public async Task<LoteDto> Handle(EditarLoteCommand command, CancellationToken ct)
    {
        var lote = await lotes.ObtenerActivoPorIdAsync(command.LoteId, ct);
        if (lote is null || !PoliticaAccesoLote.PuedeVer(command.Rol, lote, command.UsuarioId))
            throw new NotFoundException(nameof(Lote), command.LoteId);
        if (!PoliticaAccesoLote.PuedeEditar(command.Rol, lote, command.UsuarioId))
            throw new ProhibidoException("Tenés acceso de solo lectura a este lote.");

        var ahora = reloj.AhoraUtc;
        var cambios = new List<string>();
        var hectareasAnteriores = lote.SuperficieHectareas;

        if (lote.Nombre != command.Nombre.Trim())
        {
            lote.CambiarNombre(command.Nombre, ahora);
            cambios.Add("nombre");
        }

        var perimetro = MapeoLote.APerimetro(command.Perimetro);
        if (perimetro != lote.Perimetro)
        {
            var hectareas = await calculadora.CalcularHectareasAsync(perimetro, ct);
            lote.ActualizarPerimetro(perimetro, hectareas, ahora);
            cambios.Add("perimetro");
        }

        if (command.Ubicacion is { } u && UbicacionCambio(lote, u))
        {
            lote.ActualizarUbicacion(u.ProvinciaCodigo, u.ProvinciaNombre, u.DepartamentoCodigo,
                u.DepartamentoNombre, u.MunicipioNombre, u.LocalidadNombre, ahora);
            cambios.Add("ubicacion");
        }

        if (cambios.Count > 0)
        {
            await auditoria.AgregarAsync(RegistroAuditoria.Crear(
                AccionAuditoria.LoteEditado, command.UsuarioId, nameof(Lote), lote.Id, ahora,
                DetallesAuditoria.Json(new
                {
                    cambios,
                    hectareasAnteriores = cambios.Contains("perimetro") ? hectareasAnteriores : (decimal?)null,
                    hectareasNuevas = cambios.Contains("perimetro") ? lote.SuperficieHectareas : (decimal?)null
                })), ct);
            await unitOfWork.SaveChangesAsync(ct);
        }

        return LoteDto.Desde(lote, command.UsuarioId, command.Rol);
    }

    private static bool UbicacionCambio(Lote l, UbicacionDto u) =>
        Normalizar(l.ProvinciaCodigo) != Normalizar(u.ProvinciaCodigo)
        || Normalizar(l.ProvinciaNombre) != Normalizar(u.ProvinciaNombre)
        || Normalizar(l.DepartamentoCodigo) != Normalizar(u.DepartamentoCodigo)
        || Normalizar(l.DepartamentoNombre) != Normalizar(u.DepartamentoNombre)
        || Normalizar(l.MunicipioNombre) != Normalizar(u.MunicipioNombre)
        || Normalizar(l.LocalidadNombre) != Normalizar(u.LocalidadNombre);

    private static string? Normalizar(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
