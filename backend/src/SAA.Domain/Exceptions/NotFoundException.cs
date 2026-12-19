namespace SAA.Domain.Exceptions;

/// <summary>
/// Entidad inexistente → HTTP 404. La lanza el caso de uso cuando el repositorio devuelve null:
/// el repositorio no sabe si "no encontrar" es un error; el caso de uso sí.
/// </summary>
public class NotFoundException(string entidad, object id)
    : DomainException($"{entidad} con id {id} no encontrado.");
