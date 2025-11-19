# Suscriptions/Interfaces/REST/Resources

Propósito

Contiene los DTOs (resources) que representan la carga útil de requests y responses de la API.

Qué incluir

- Request DTOs para endpoints (por ejemplo `CreatePlanRequest`).
- Response DTOs para resultados (por ejemplo `PlanResponse`).

Convenciones importantes

- En los responses de Plan, incluye: `id`, `name`, `maxUsers`, `monetizationStrategyId` — NO incluir `isDefault` en la respuesta, según requerimiento.
- Valida tamaños y restricciones en DTOs y/o en Application validators.

Regla

Los resources son objetos de transporte; conviértelos a comandos o DTOs de Application usando mappers en `Transform`.
