using MediatR;
using SAA.Application.Features.Aplicaciones.Common;
using SAA.Domain.Enums;

namespace SAA.Application.Features.Aplicaciones.Commands.RegistrarAplicacion;

/// <summary>HU-15: registra una aplicación en el ciclo activo del lote. Lo puede hacer quien puede editar el lote.</summary>
public sealed record RegistrarAplicacionCommand(
    int UsuarioId,
    string Rol,
    int LoteId,
    int ProductoId,
    decimal Dosis,
    UnidadMedida Unidad,
    DateOnly FechaAplicacion,
    string? Observaciones) : IRequest<AplicacionDto>;
