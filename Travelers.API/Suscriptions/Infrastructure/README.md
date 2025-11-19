# Suscriptions/Infrastructure

Propósito

Contiene implementaciones concretas necesarias por el bounded context Suscriptions: accesos a BD (EF Core), implementaciones de repositorios, mapeos y adaptadores externos.

Qué incluir

- `Persistence/`: implementación de repositorios (ej. `EfPlanRepository`), DbContext configurations y migrations.
- Adaptadores a servicios externos si aplica.

Reglas

- Evita lógica de negocio aquí; implementa las interfaces definidas en `Domain`.
- Mantén mapeos entre entidades de dominio y tablas aquí.
