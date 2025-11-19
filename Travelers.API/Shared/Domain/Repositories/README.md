# Shared/Domain/Repositories

Propósito

Interfaces y contratos de repositorios que pueden ser implementados por distintos bounded contexts.

Qué debe ir aquí

- Interfaces genéricas (`IRepository<T>`, `IReadOnlyRepository<T>`) si la solución las usa.
- Contratos que definen operaciones comunes a varias entidades.

Reglas

Evita poner implementaciones concretas aquí; sólo interfaces y contratos.
