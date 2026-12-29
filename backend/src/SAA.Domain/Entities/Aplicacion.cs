using SAA.Domain.Enums;
using SAA.Domain.Exceptions;

namespace SAA.Domain.Entities;

/// <summary>
/// RF15 / HU-15: aplicación de un fertilizante o agroquímico del catálogo en el ciclo activo de un lote.
/// Resuelve la relación muchos a muchos entre ciclo y producto con atributos propios (dosis, unidad, fecha).
///
/// Reglas:
///  - Solo en un ciclo activo (planificado o en curso). Se admite antes de la siembra porque la
///    fertilización de base o un herbicida preemergente se aplican antes de sembrar o trasplantar.
///  - Solo con productos activos del catálogo.
///  - La fecha no puede ser posterior a hoy: se registra lo que ya se aplicó.
/// </summary>
public class Aplicacion : BaseEntity
{
    public const int LongitudMaximaObservaciones = 1000;
    /// <summary>decimal(10,4) en la base: hasta 999.999,9999.</summary>
    public const decimal DosisMaxima = 999_999.9999m;

    public int CicloId { get; private set; }
    public int ProductoId { get; private set; }
    public decimal Dosis { get; private set; }
    public UnidadMedida Unidad { get; private set; }
    public DateOnly FechaAplicacion { get; private set; }
    public string? Observaciones { get; private set; }
    public int RegistradaPorId { get; private set; }
    public DateTimeOffset CreadoEn { get; private set; }

    private Aplicacion() { } // EF Core

    public static Aplicacion Registrar(
        CicloProductivo ciclo,
        ProductoCatalogo producto,
        decimal dosis,
        UnidadMedida unidad,
        DateOnly fechaAplicacion,
        string? observaciones,
        int registradaPorId,
        DateTimeOffset ahora)
    {
        ArgumentNullException.ThrowIfNull(ciclo);
        ArgumentNullException.ThrowIfNull(producto);
        if (!ciclo.EstaActivo)
            throw new DomainRuleException("El ciclo ya fue cosechado: no se pueden registrar aplicaciones nuevas.");
        if (!producto.Activo)
            throw new DomainRuleException($"El producto \"{producto.NombreComercial}\" está desactivado en el catálogo.");
        if (dosis <= 0) throw new DomainRuleException("La dosis debe ser mayor que cero.");
        if (dosis > DosisMaxima) throw new DomainRuleException("La dosis supera el máximo admitido.");
        if (decimal.Round(dosis, 4) != dosis) throw new DomainRuleException("La dosis admite hasta 4 decimales.");
        if (!Enum.IsDefined(unidad)) throw new DomainRuleException("La unidad de medida no es válida.");
        if (fechaAplicacion > DateOnly.FromDateTime(ahora.UtcDateTime))
            throw new DomainRuleException("La fecha de aplicación no puede ser posterior a hoy.");

        var obs = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim();
        if (obs?.Length > LongitudMaximaObservaciones)
            throw new DomainRuleException($"Las observaciones no pueden superar los {LongitudMaximaObservaciones} caracteres.");

        return new Aplicacion
        {
            CicloId = ciclo.Id,
            ProductoId = producto.Id,
            Dosis = dosis,
            Unidad = unidad,
            FechaAplicacion = fechaAplicacion,
            Observaciones = obs,
            RegistradaPorId = registradaPorId,
            CreadoEn = ahora
        };
    }
}
