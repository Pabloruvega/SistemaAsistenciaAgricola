using FluentValidation;
using SAA.Domain.Exceptions;
using SAA.Domain.Policies;
using SAA.Domain.ValueObjects;

namespace SAA.Application.Common.Validators;

/// <summary>
/// Reglas reutilizables por varios Validators. Delegan en el dominio (Email, PoliticaContrasena)
/// para que la regla exista en un solo lugar y no se duplique.
/// </summary>
public static class ReglasValidacion
{
    public static readonly string MensajeContrasena =
        $"La contraseña debe tener entre {PoliticaContrasena.LongitudMinima} y {PoliticaContrasena.LongitudMaxima} " +
        "caracteres, con al menos una letra y un número.";

    /// <summary>Contraseña que cumple la política del dominio (HU-04).</summary>
    public static IRuleBuilderOptions<T, string> CumplePoliticaContrasena<T>(this IRuleBuilder<T, string> regla) =>
        regla.Must(c => PoliticaContrasena.Validar(c).Count == 0).WithMessage(MensajeContrasena);

    /// <summary>Correo con formato válido según el Value Object Email.</summary>
    public static IRuleBuilderOptions<T, string> EsEmailValido<T>(this IRuleBuilder<T, string> regla) =>
        regla.Must(TieneFormatoDeEmail).WithMessage("El correo electrónico no tiene un formato válido.");

    private static bool TieneFormatoDeEmail(string? email)
    {
        try
        {
            Email.Crear(email);
            return true;
        }
        catch (DomainRuleException)
        {
            return false;
        }
    }
}
