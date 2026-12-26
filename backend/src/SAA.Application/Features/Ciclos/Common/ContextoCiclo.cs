using SAA.Application.Common.Exceptions;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.Policies;

namespace SAA.Application.Features.Ciclos.Common;

/// <summary>
/// Pasos repetidos de los casos de uso de ciclos: obtener el lote respetando los permisos y
/// obtener el cultivo y la variedad del catálogo.
/// Un lote que el usuario no puede ver responde 404 (no se revela que existe); si puede verlo
/// pero no editarlo, 403. Igual que en lotes.
/// </summary>
internal static class ContextoCiclo
{
    public static async Task<Lote> ObtenerLoteAsync(
        ILoteRepositorio lotes, int loteId, int usuarioId, string rol, bool paraEditar, CancellationToken ct)
    {
        var lote = await lotes.ObtenerActivoPorIdAsync(loteId, ct);
        if (lote is null || !PoliticaAccesoLote.PuedeVer(rol, lote, usuarioId))
            throw new NotFoundException(nameof(Lote), loteId);
        if (paraEditar && !PoliticaAccesoLote.PuedeEditar(rol, lote, usuarioId))
            throw new ProhibidoException("Tenés acceso de solo lectura a este lote.");
        return lote;
    }

    public static async Task<(TipoCultivo Cultivo, VariedadCultivo? Variedad)> ObtenerCultivoAsync(
        ITipoCultivoRepositorio catalogo, int tipoCultivoId, int? variedadCultivoId, CancellationToken ct)
    {
        var cultivo = await catalogo.ObtenerPorIdAsync(tipoCultivoId, ct)
            ?? throw new NotFoundException(nameof(TipoCultivo), tipoCultivoId);
        VariedadCultivo? variedad = null;
        if (variedadCultivoId is { } id)
            variedad = await catalogo.ObtenerVariedadPorIdAsync(id, ct)
                ?? throw new NotFoundException(nameof(VariedadCultivo), id);
        return (cultivo, variedad);
    }
}
