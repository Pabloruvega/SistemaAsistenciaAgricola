using MediatR;
using SAA.Application.Features.Ciclos.Common;

namespace SAA.Application.Features.Ciclos.Commands.IniciarCiclo;

/// <summary>Registra la fecha real de siembra o trasplante: el ciclo pasa de Planificado a EnCurso.</summary>
public sealed record IniciarCicloCommand(int UsuarioId, string Rol, int LoteId, DateOnly FechaSiembra) : IRequest<CicloDto>;
