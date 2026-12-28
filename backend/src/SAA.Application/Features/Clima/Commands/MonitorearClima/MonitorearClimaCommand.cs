using MediatR;

namespace SAA.Application.Features.Clima.Commands.MonitorearClima;

/// <summary>
/// Una vuelta del monitoreo climático (RF12, RNF06): la ejecuta el proceso en segundo plano cada 30 minutos
/// o el Super Administrador a mano. No tiene usuario: la actúa el sistema.
/// </summary>
public sealed record MonitorearClimaCommand(int DiasPronostico = 3) : IRequest<ResultadoMonitoreo>;

/// <summary>
/// Resumen de la vuelta. LotesSinPronostico: lotes cuyo pronóstico no se pudo obtener (ningún proveedor
/// respondió); se reintentan en la vuelta siguiente (RNF20).
/// ServicioDisponible: false si ninguna consulta respondió (el proceso reintenta a los 5 minutos);
/// null si no hubo nada que consultar.
/// </summary>
public sealed record ResultadoMonitoreo(
    int CiclosRevisados,
    int AlertasNuevas,
    int EmailsEnviados,
    IReadOnlyList<int> LotesSinPronostico,
    bool? ServicioDisponible = null,
    bool AvisoAdministradorEnviado = false);
