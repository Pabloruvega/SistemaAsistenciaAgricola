using MediatR;
using SAA.Application.Features.Usuarios.Common;

namespace SAA.Application.Features.Usuarios.Queries.ListarUsuarios;

/// <summary>Listado de usuarios para la pantalla de administración (Administrador y Super Administrador).</summary>
public sealed record ListarUsuariosQuery : IRequest<IReadOnlyList<UsuarioDto>>;
