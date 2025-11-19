# Suscriptions/Domain/Model/Events

Propósito

Contiene eventos de dominio generados por cambios de estado de aggregates (ej. `PlanCreated`, `PlanUpdated`).

Qué incluir

- Clases de evento que implementen una interfaz de evento (`IEvent`).
- Metadata mínima: timestamp, aggregate id, datos inmutables del evento.

Reglas

- Los eventos deben ser inmutables.
- Sólo incluir la información necesaria para reaccionar al evento.
