using SAA.Domain.Exceptions;

namespace SAA.Domain.Entities;

/// <summary>
/// Catálogo de roles (tabla rol). Los cuatro roles del sistema (ver Constants/NombresRol)
/// tienen EsSistema = true y no pueden editarse ni eliminarse.
/// </summary>
public class Rol : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public bool EsSistema { get; private set; }

    private Rol() { } // requerido por EF Core

    public static Rol Crear(string nombre, bool esSistema)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainRuleException("El rol debe tener nombre.");

        return new Rol { Nombre = nombre.Trim(), EsSistema = esSistema };
    }
}
