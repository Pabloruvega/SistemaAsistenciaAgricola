using SAA.Domain.ValueObjects;

namespace SAA.Infrastructure.Services.Clima;

/// <summary>Un proveedor concreto de pronóstico. Si falla, lanza ProveedorPronosticoException.</summary>
public interface IProveedorPronostico
{
    string Nombre { get; }
    Task<IReadOnlyList<PronosticoDiario>> ObtenerAsync(Coordenada punto, int dias, CancellationToken ct);
}

/// <summary>El proveedor no respondió, tardó demasiado o devolvió algo inesperado.</summary>
public sealed class ProveedorPronosticoException(string message, Exception? inner = null) : Exception(message, inner);
