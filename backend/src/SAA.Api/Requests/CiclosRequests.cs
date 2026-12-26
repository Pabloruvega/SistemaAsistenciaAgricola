using SAA.Application.Features.Ciclos.Common;
using SAA.Domain.Enums;

namespace SAA.Api.Requests;

/// <summary>
/// Cuerpo para planificar el ciclo de un lote. Ejemplo mínimo (marco y riego recomendados del cultivo):
/// { "tipoCultivoId": 1, "variedadCultivoId": 1, "modalidad": "Trasplante", "mesEstimadoInicio": 10 }
/// </summary>
public sealed record PlanificarCicloRequest(
    int TipoCultivoId,
    int? VariedadCultivoId,
    ModalidadSiembra Modalidad,
    int MesEstimadoInicio,
    MarcoDto? Marco = null,
    TipoRiego? Riego = null);

/// <summary>Cuerpo para modificar la configuración: todos los valores, sin precarga.</summary>
public sealed record ModificarConfiguracionRequest(
    int TipoCultivoId,
    int? VariedadCultivoId,
    ModalidadSiembra Modalidad,
    int MesEstimadoInicio,
    MarcoDto Marco,
    TipoRiego Riego);

/// <summary>{ "fechaSiembra": "2026-10-15" }</summary>
public sealed record IniciarCicloRequest(DateOnly FechaSiembra);
