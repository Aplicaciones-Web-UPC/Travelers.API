# Shared/Infrastructure

Propósito

Implementaciones de infraestructura reutilizables: convenciones de EF Core, utilidades para logging, configuración de DI, adaptadores comunes.

Qué incluir

- Convenciones de EF (snake_case naming, configuraciones globales).
- Extensions para `IServiceCollection` y `IApplicationBuilder` que son compartidas.
- Integraciones con librerías comunes (por ejemplo, mediators, logging adapters) cuando son cross-cutting.

Regla

No coloques implementaciones específicas del dominio aquí; esas van en el folder Infrastructure del bounded context correspondiente.
