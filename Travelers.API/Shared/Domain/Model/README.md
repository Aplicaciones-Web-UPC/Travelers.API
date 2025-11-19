# Shared/Domain/Model

Propósito

Modelos de dominio que son compartidos y eventos comunes entre bounded contexts.

Qué incluir

- Event interfaces (por ejemplo `IEvent`) y eventos cross-cutting.
- Objetos/DTOs de dominio que puedan reutilizarse.

Regla práctica

Si el modelo representa algo de negocio que varios bounded contexts necesitan entender de manera idéntica, ubícalo aquí.
