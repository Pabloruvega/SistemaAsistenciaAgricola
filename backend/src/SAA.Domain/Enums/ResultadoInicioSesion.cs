namespace SAA.Domain.Enums;

/// <summary>Resultado de evaluar un intento de inicio de sesión (RF02).</summary>
public enum ResultadoInicioSesion
{
    Exitoso = 1,
    CredencialesInvalidas = 2,   // mensaje genérico: no se indica qué dato falló
    CuentaBloqueada = 3,
    CuentaNoActivada = 4
}
