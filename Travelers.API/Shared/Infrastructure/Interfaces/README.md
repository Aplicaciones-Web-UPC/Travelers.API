# Shared/Infrastructure/Interfaces

Propósito

Contratos y adaptadores de infraestructura que pueden ser implementados por múltiples bounded contexts (por ejemplo, caches, message brokers, providers externos).

Qué incluir

- Interfaces para proveedores externos (ILogger providers, cache abstractions, message brokers).
- Factories o adaptadores que puedan reutilizarse.

Regla

Implementaciones concretas deben ir en la carpeta `Persistence` o en `Infrastructure` del bounded context que las consume.
