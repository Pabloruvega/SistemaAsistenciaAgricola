using SAA.Domain.Entities;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Aplicaciones.Common;

/// <summary>Completa los nombres de producto y de quien registró cada aplicación.</summary>
internal static class MapeoAplicacion
{
    public static async Task<IReadOnlyList<AplicacionDto>> ADtosAsync(
        IReadOnlyList<Aplicacion> aplicaciones,
        IProductoCatalogoRepositorio productos,
        IUsuarioRepositorio usuarios,
        CancellationToken ct)
    {
        if (aplicaciones.Count == 0) return [];
        // El catálogo es chico: se trae entero, incluidos los desactivados (una aplicación vieja puede usar uno)
        var catalogo = (await productos.ListarAsync(incluirInactivos: true, ct)).ToDictionary(p => p.Id);
        var nombres = new Dictionary<int, string>();
        foreach (var id in aplicaciones.Select(a => a.RegistradaPorId).Distinct())
            nombres[id] = (await usuarios.ObtenerPorIdAsync(id, ct))?.NombreCompleto ?? "Usuario eliminado";

        return aplicaciones.Select(a =>
        {
            var p = catalogo.GetValueOrDefault(a.ProductoId);
            return new AplicacionDto(a.Id, a.ProductoId, p?.NombreComercial ?? "Producto desconocido",
                p?.Tipo ?? Domain.Enums.TipoProducto.Otro, a.Dosis, a.Unidad, a.FechaAplicacion, a.Observaciones,
                nombres[a.RegistradaPorId], a.CreadoEn);
        }).ToList();
    }
}
