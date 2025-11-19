# Shared/Application

Propósito

Contiene componentes de la capa de aplicación que son reutilizables entre bounded contexts: casos de uso genéricos, interfaces de mediación, DTOs y handlers comunes.

Qué debe ir aquí

- Abstracciones de Application que no pertenecen a un dominio específico.
- Handlers, pipelines o middlewares compartidos entre contextos.
- DTOs/Contracts que son consumidos por más de un contexto.

¿Cuándo crear algo aquí?

Cuando la lógica o DTO se usa en más de un bounded context y no pertenece conceptualmente a ninguno en particular.

Ejemplo

- Un `IUnitOfWork` o un `IRepository<T>` genérico que varios contextos usen.

