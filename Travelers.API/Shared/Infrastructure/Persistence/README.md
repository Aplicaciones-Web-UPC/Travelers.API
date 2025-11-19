# Shared/Infrastructure/Persistence

Propósito

Convenciones y utilidades de persistencia compartidas (por ejemplo, configuración global de EF Core, helpers para naming conventions, extensiones de ModelBuilder).

Qué incluir

- Extensiones `ModelBuilder` reutilizables.
- Conventions para snake_case y configuración global de auditoría.
- Tipos auxiliares para mapping genérico.

Regla

No añadas configuraciones de entidades específicas de un bounded context aquí; esas deben ir en la carpeta `Infrastructure/Persistence` del contexto correspondiente, pero puedes usar extensiones compartidas desde aquí.
