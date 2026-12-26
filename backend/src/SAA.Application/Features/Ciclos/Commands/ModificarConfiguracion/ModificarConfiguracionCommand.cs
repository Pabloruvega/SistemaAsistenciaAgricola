using MediatR;
using SAA.Application.Features.Ciclos.Common;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Ciclos.Commands.ModificarConfiguracion;

/// <summary>
/// Modifica la configuración del ciclo activo del lote (RF09). Se envían todos los valores:
/// al editar no se precarga nada, para no pisar lo que el usuario dejó.
/// </summary>
public sealed record ModificarConfiguracionCommand(
    int UsuarioId,
    string Rol,
    int LoteId,
    int TipoCultivoId,
    int? VariedadCultivoId,
    ModalidadSiembra Modalidad,
    int MesEstimadoInicio,
    MarcoDto Marco,
    TipoRiego Riego) : IRequest<CicloDto>;
