# Shared/Domain

Propósito

Contiene elementos del dominio que son compartidos entre bounded contexts: contratos, bases para entidades, interfaces de repositorio comunes y value objects reutilizables.

Qué debe ir aquí

- Interfaces de dominio reutilizables (por ejemplo, `IAuditable`, `IEntity` genérico si aplica).
- Modelos base: auditable base class, base entity con `Id` común.
- Value objects que verdaderamente se comparten entre contextos.

Cuándo usar

Cuando un objeto o interfaz modela una abstracción que varios contextos necesitan y no pertenece exclusivamente a uno solo.
