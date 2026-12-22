using MediatR;
using SAA.Application.Features.Usuarios.Common;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Usuarios.Queries.ListarUsuarios;

public sealed class ListarUsuariosHandler(IUsuarioRepositorio usuarios)
    : IRequestHandler<ListarUsuariosQuery, IReadOnlyList<UsuarioDto>>
{
    public async Task<IReadOnlyList<UsuarioDto>> Handle(ListarUsuariosQuery query, CancellationToken ct)
    {
        var lista = await usuarios.ListarAsync(ct);
        return lista.Select(u => UsuarioDto.Desde(u, u.Rol?.Nombre ?? string.Empty)).ToList();
    }
}
