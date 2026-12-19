using System.Net.Mail;
using SAA.Domain.Exceptions;

namespace SAA.Domain.ValueObjects;

/// <summary>
/// Correo electrónico válido y normalizado (sin espacios, en minúsculas).
/// Si existe una instancia de Email, el correo ya es válido: no hace falta revalidarlo.
/// </summary>
public sealed class Email : ValueObject
{
    public const int LongitudMaxima = 254;

    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email Crear(string? email)
    {
        var normalizado = (email ?? string.Empty).Trim().ToLowerInvariant();

        if (normalizado.Length == 0)
            throw new DomainRuleException("El correo electrónico es obligatorio.");
        if (normalizado.Length > LongitudMaxima)
            throw new DomainRuleException($"El correo electrónico no puede superar los {LongitudMaxima} caracteres.");

        // El dominio (parte después de @) debe tener al menos un punto: "pablo@ejemplo" no es válido.
        if (!MailAddress.TryCreate(normalizado, out var direccion)
            || direccion.Address != normalizado
            || !direccion.Host.Contains('.'))
            throw new DomainRuleException("El correo electrónico no tiene un formato válido.");

        return new Email(normalizado);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
