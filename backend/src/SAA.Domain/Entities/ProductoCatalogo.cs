using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Domain.Entities;

/// <summary>
/// RF14 / HU-14: agroquímico o fertilizante del catálogo que usan las aplicaciones (RF15).
/// Lo gestiona solo el Super Administrador. Nunca se borra: se desactiva, para que las aplicaciones
/// ya registradas sigan apuntando a un producto válido, y se puede reactivar.
/// </summary>
public class ProductoCatalogo : BaseEntity
{
    public const int LongitudMaximaNombre = 150;

    public string NombreComercial { get; private set; } = string.Empty;
    public TipoProducto Tipo { get; private set; }
    public UnidadMedida UnidadPorDefecto { get; private set; }
    public bool Activo { get; private set; }
    public DateTimeOffset CreadoEn { get; private set; }

    private ProductoCatalogo() { } // EF Core

    public static ProductoCatalogo Crear(string nombreComercial, TipoProducto tipo, UnidadMedida unidadPorDefecto, DateTimeOffset ahora)
    {
        var producto = new ProductoCatalogo { Activo = true, CreadoEn = ahora };
        producto.Asignar(nombreComercial, tipo, unidadPorDefecto);
        return producto;
    }

    /// <summary>Un producto desactivado también se puede corregir (por ejemplo, un nombre mal escrito).</summary>
    public void Editar(string nombreComercial, TipoProducto tipo, UnidadMedida unidadPorDefecto) =>
        Asignar(nombreComercial, tipo, unidadPorDefecto);

    /// <summary>Deja de ofrecerse al registrar aplicaciones; las ya registradas no cambian.</summary>
    public void Desactivar()
    {
        if (!Activo) throw new DomainRuleException("El producto ya está desactivado.");
        Activo = false;
    }

    public void Activar()
    {
        if (Activo) throw new DomainRuleException("El producto ya está activo.");
        Activo = true;
    }

    /// <summary>Nombre sin espacios sobrantes; es lo que se compara para no repetir productos.</summary>
    public static string NormalizarNombre(string nombre) =>
        string.Join(' ', (nombre ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries));

    private void Asignar(string nombreComercial, TipoProducto tipo, UnidadMedida unidad)
    {
        var nombre = NormalizarNombre(nombreComercial);
        if (nombre.Length == 0) throw new DomainRuleException("El nombre comercial es obligatorio.");
        if (nombre.Length > LongitudMaximaNombre)
            throw new DomainRuleException($"El nombre comercial no puede superar los {LongitudMaximaNombre} caracteres.");
        if (!Enum.IsDefined(tipo)) throw new DomainRuleException("El tipo de producto no es válido.");
        if (!Enum.IsDefined(unidad)) throw new DomainRuleException("La unidad de medida no es válida.");

        NombreComercial = nombre;
        Tipo = tipo;
        UnidadPorDefecto = unidad;
    }
}
