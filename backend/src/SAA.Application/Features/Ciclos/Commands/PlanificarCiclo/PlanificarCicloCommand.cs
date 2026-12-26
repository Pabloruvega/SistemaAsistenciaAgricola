using MediatR;
using SAA.Application.Features.Ciclos.Common;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Ciclos.Commands.PlanificarCiclo;

/// <summary>
/// Crea el ciclo productivo de un lote en estado Planificado, con su configuración (RF09, HU-09).
/// Marco y Riego son opcionales: si no vienen, se precargan los recomendados del cultivo.
/// </summary>
public sealed record PlanificarCicloCommand(
    int UsuarioId,
    string Rol,
    int LoteId,
    int TipoCultivoId,
    int? VariedadCultivoId,
    ModalidadSiembra Modalidad,
    int MesEstimadoInicio,
    MarcoDto? Marco = null,
    TipoRiego? Riego = null) : IRequest<CicloDto>;
