using MediatR;
using SAA.Application.Contracts.Infrastructure;
using SAA.Domain.Constants;
using SAA.Domain.Entities;
using SAA.Domain.Enums;
using SAA.Domain.Exceptions;
using SAA.Domain.Interfaces;
using SAA.Domain.Policies;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Features.Usuarios.Commands.InicializarSuperAdministrador;

/// <summary>
/// Resuelve el "problema del huevo y la gallina" de RF01: solo un Administrador puede
/// registrar usuarios, así que el primero se crea desde la configuración.
/// Es idempotente: si ya hay un Super Administrador, no hace nada.
/// </summary>
public sealed class InicializarSuperAdministradorHandler(
    IUsuarioRepositorio usuarios,
    IRolRepositorio roles,
    IPasswordHasher hasher,
    IRegistroAuditoriaRepositorio auditoria,
    IReloj reloj,
    IUnitOfWork unitOfWork)
    : IRequestHandler<InicializarSuperAdministradorCommand, ResultadoInicializacion>
{
    public async Task<ResultadoInicializacion> Handle(InicializarSuperAdministradorCommand command, CancellationToken ct)
    {
        // 1. Si ya existe un Super Administrador, no se toca nada (aunque cambien las variables)
        if (await usuarios.ExisteConRolAsync(NombresRol.SuperAdministrador, ct))
            return ResultadoInicializacion.YaExistia;

        // 2. Sin variables configuradas no se crea nada (la API arranca igual)
        if (string.IsNullOrWhiteSpace(command.Email) || string.IsNullOrWhiteSpace(command.Contrasena))
            return ResultadoInicializacion.SinConfiguracion;

        // 3. La contraseña inicial debe cumplir la misma política que cualquier otra
        var errores = PoliticaContrasena.Validar(command.Contrasena);
        if (errores.Count > 0)
            throw new DomainRuleException("SUPERADMIN_PASSWORD no cumple la política de contraseñas: " + string.Join(" ", errores));

        var email = Email.Crear(command.Email); // valida el formato
        if (await usuarios.ExisteEmailAsync(email, ct))
            throw new DomainRuleException($"Ya existe un usuario con el correo {email} y no es Super Administrador.");

        var rol = await roles.ObtenerPorNombreAsync(NombresRol.SuperAdministrador, ct)
            ?? throw new NotFoundException(nameof(Rol), NombresRol.SuperAdministrador);

        // 4. Crear y guardar en una sola transacción
        var superAdmin = Usuario.CrearSuperAdministradorInicial(
            string.IsNullOrWhiteSpace(command.Nombre) ? "Super Administrador" : command.Nombre,
            email,
            hasher.Hash(command.Contrasena),
            rol.Id,
            reloj.AhoraUtc);

        await usuarios.AgregarAsync(superAdmin, ct);
        // Lo ejecuta el sistema al arrancar: el autor es el propio Super Administrador (se completa al guardar)
        await auditoria.AgregarAsync(RegistroAuditoria.CrearSobreEntidadNueva(
            AccionAuditoria.SuperAdministradorInicialCreado, null, superAdmin, reloj.AhoraUtc), ct);
        await unitOfWork.SaveChangesAsync(ct);

        return ResultadoInicializacion.Creado;
    }
}
