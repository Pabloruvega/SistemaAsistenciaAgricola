using FluentValidation;
using MediatR;

namespace SAA.Application.Common.Behaviors;

/// <summary>
/// Pipeline de MediatR (Unidad 5, punto 6.3): ejecuta los Validators del request ANTES del Handler.
/// Si hay errores, lanza ValidationException y el GlobalExceptionHandler responde 400 con
/// todos los errores juntos. El Handler nunca recibe datos inválidos.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // Sin validators registrados para este tipo → continuar
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var resultados = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var errores = resultados
            .SelectMany(r => r.Errors)
            .Where(e => e is not null)
            .ToList();

        if (errores.Count > 0)
            throw new ValidationException(errores);

        return await next(); // sin esto, todos los endpoints devolverían null
    }
}
