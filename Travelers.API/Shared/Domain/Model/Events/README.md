# Shared/Domain/Model/Events

Propósito

Contiene interfaces y eventos de dominio que pueden ser reutilizados por múltiples bounded contexts, por ejemplo `IEvent`.

Qué incluir

- `IEvent` (contrato mínimo de eventos)
- Eventos cross-cutting que sean consumidos por más de un contexto.

Regla

Mantén los eventos inmutables y documentados. Implementaciones de handlers específicos deben estar en cada bounded context.
