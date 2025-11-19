# Suscriptions/Interfaces/REST/Transform

Propósito

Contiene mappers y transformadores que convierten entre Resources (API) y los objetos de Application o Domain (comandos, DTOs).

Qué incluir

- Clases `PlanMapper` que conviertan `CreatePlanRequest` a `CreatePlanCommand` y `Plan` a `PlanResponse`.
- Extensiones para `IServiceCollection` si necesitas registrar AutoMapper profiles.

Regla

Evita lógica de dominio en los mappers; solo transforma datos entre capas.
