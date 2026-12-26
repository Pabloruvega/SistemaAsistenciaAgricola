using SAA.Domain.Exceptions;

namespace SAA.Domain.Entities;

/// <summary>
/// Variedad o híbrido de un cultivo del catálogo (tabla variedad_cultivo), por ejemplo
/// "Valcatorce INTA" para la cebolla o "HM 1892" para el tomate para industria.
///
/// Decisión de diseño: la variedad solo guarda lo que cambia entre variedades (ciclo y rendimiento).
/// El marco de plantación, el riego y los datos de semilla siguen siendo los del cultivo.
/// Cuando una variedad no tiene un dato con fuente verificable, queda nulo y se usa el del cultivo.
/// </summary>
public class VariedadCultivo : BaseEntity
{
    public int TipoCultivoId { get; private set; }
    public string Nombre { get; private set; } = string.Empty;

    /// <summary>Empresa u organismo que obtuvo la variedad (por ejemplo "INTA EEA La Consulta").</summary>
    public string? Obtentor { get; private set; }

    /// <summary>Ciclo propio de la variedad en días. Nulo: se usa el del cultivo.</summary>
    public int? CicloVegetativoDias { get; private set; }

    /// <summary>Variación esperada del ciclo en días. Nula: se usa la del cultivo.</summary>
    public int? VariacionCicloDias { get; private set; }

    /// <summary>Rendimiento típico de la variedad en kg/ha. Nulo: se usa el del cultivo.</summary>
    public decimal? RendimientoTipicoKgHa { get; private set; }

    public bool Activo { get; private set; } = true;

    private VariedadCultivo() { } // requerido por EF Core

    /// <summary>Factory method: única forma de crear una variedad válida.</summary>
    public static VariedadCultivo Crear(
        int tipoCultivoId,
        string nombre,
        string? obtentor = null,
        int? cicloVegetativoDias = null,
        int? variacionCicloDias = null,
        decimal? rendimientoTipicoKgHa = null)
    {
        if (tipoCultivoId <= 0)
            throw new DomainRuleException("La variedad debe pertenecer a un cultivo.");
        if (string.IsNullOrWhiteSpace(nombre))
            throw new DomainRuleException("La variedad debe tener nombre.");
        if (cicloVegetativoDias is <= 0)
            throw new DomainRuleException("El ciclo de la variedad debe ser mayor que cero.");
        if (variacionCicloDias is < 0)
            throw new DomainRuleException("La variación del ciclo de la variedad no puede ser negativa.");
        if (rendimientoTipicoKgHa is <= 0)
            throw new DomainRuleException("El rendimiento de la variedad debe ser mayor que cero.");

        return new VariedadCultivo
        {
            TipoCultivoId = tipoCultivoId,
            Nombre = nombre.Trim(),
            Obtentor = string.IsNullOrWhiteSpace(obtentor) ? null : obtentor.Trim(),
            CicloVegetativoDias = cicloVegetativoDias,
            VariacionCicloDias = variacionCicloDias,
            RendimientoTipicoKgHa = rendimientoTipicoKgHa
        };
    }

    /// <summary>Ciclo a usar: el de la variedad si lo tiene, si no el del cultivo.</summary>
    public int CicloEfectivoDias(TipoCultivo cultivo)
    {
        Validar(cultivo);
        return CicloVegetativoDias ?? cultivo.CicloVegetativoDias;
    }

    /// <summary>Variación del ciclo a usar: la de la variedad si la tiene, si no la del cultivo.</summary>
    public int VariacionEfectivaDias(TipoCultivo cultivo)
    {
        Validar(cultivo);
        return VariacionCicloDias ?? cultivo.VariacionCicloDias;
    }

    /// <summary>Rendimiento a usar: el de la variedad si lo tiene, si no el del cultivo.</summary>
    public decimal RendimientoEfectivoKgHa(TipoCultivo cultivo)
    {
        Validar(cultivo);
        return RendimientoTipicoKgHa ?? cultivo.RendimientoTipicoKgHa;
    }

    public void Desactivar() => Activo = false;
    public void Activar() => Activo = true;

    private void Validar(TipoCultivo cultivo)
    {
        if (cultivo.Id != TipoCultivoId)
            throw new DomainRuleException($"La variedad {Nombre} no pertenece al cultivo {cultivo.Nombre}.");
    }
}
