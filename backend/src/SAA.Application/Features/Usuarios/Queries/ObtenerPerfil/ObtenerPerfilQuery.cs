using MediatR;
using SAA.Application.Features.Usuarios.Common;

namespace SAA.Application.Features.Usuarios.Queries.ObtenerPerfil;

/// <summary>Datos del usuario autenticado (el Id sale del token, nunca del cliente).</summary>
public sealed record ObtenerPerfilQuery(int UsuarioId) : IRequest<UsuarioDto>;
