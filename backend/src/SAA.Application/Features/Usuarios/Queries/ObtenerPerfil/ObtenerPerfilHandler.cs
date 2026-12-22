using MediatR;
using SAA.Application.Features.Usuarios.Common;
using SAA.Domain.Entities;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;

namespace SAA.Application.Features.Usuarios.Queries.ObtenerPerfil;

public sealed class ObtenerPerfilHandler(IUsuarioRepositorio usuarios) : IRequestHandler<ObtenerPerfilQuery, UsuarioDto>
{
    public async Task<UsuarioDto> Handle(ObtenerPerfilQuery query, CancellationToken ct)
    {
        var usuario = await usuarios.ObtenerPorIdAsync(query.UsuarioId, ct)
            ?? throw new NotFoundException(nameof(Usuario), query.UsuarioId);

        return UsuarioDto.Desde(usuario, usuario.Rol?.Nombre ?? string.Empty);
    }
}
