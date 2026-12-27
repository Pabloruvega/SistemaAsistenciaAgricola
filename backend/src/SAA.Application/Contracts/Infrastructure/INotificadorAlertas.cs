using SAA.Domain.Enums;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Contracts.Infrastructure;

/// <summary>
/// Puerto del aviso de alertas climáticas por email (RF13). En desarrollo se escribe en la consola y en
/// producción se envía con Resend. La notificación push se suma en la Fase 6 (PWA).
/// Devuelve true si el correo salió; un fallo del proveedor no debe cortar el monitoreo (C02).
/// </summary>
public interface INotificadorAlertas
{
    Task<bool> EnviarEmailAsync(Email destino, string nombre, AvisoAlertas aviso, CancellationToken ct = default);
}

/// <summary>Todas las alertas nuevas de un lote en una misma vuelta del monitoreo, en un solo correo.</summary>
public sealed record AvisoAlertas(int LoteId, string Lote, string Cultivo, string Proveedor, IReadOnlyList<AlertaAvisada> Alertas);

/// <summary>Valor y Umbral en °C, mm o km/h según el evento.</summary>
public sealed record AlertaAvisada(TipoEventoClimatico Evento, DateOnly Fecha, decimal ValorPronosticado, decimal Umbral, string AccionRecomendada);
