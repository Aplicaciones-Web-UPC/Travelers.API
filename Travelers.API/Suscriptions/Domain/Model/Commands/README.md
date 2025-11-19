# Suscriptions/Domain/Model/Commands

Propósito

Contiene objetos de comando que representan intenciones de cambio en el dominio (es parte del patrón CQRS). Los comandos son simples DTOs inmutables que describen una acción.

Qué incluir

- Clases de comando (por ejemplo `CreatePlanCommand`).
- Validaciones específicas del comando (si no pertenecen al dominio).

Regla

La lógica para ejecutar un comando reside en un handler en `Application` o en `Application/Internal`. No pongas handlers aquí; sólo los DTOs del comando.
