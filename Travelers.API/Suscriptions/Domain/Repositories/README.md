# Suscriptions/Domain/Repositories

Propósito

Contiene interfaces de repositorio específicas del bounded context Suscriptions (por ejemplo `IPlanRepository`).

Qué debe incluir

- Interfaces que definan la persistencia necesaria para el dominio (persistir aggregates, operaciones de búsqueda por reglas de negocio).
- Contratos asíncronos (Task/ValueTask) y métodos específicos (por ejemplo, `ExistsByNameAsync`, `GetDefaultPlanAsync`).

Reglas

- Las implementaciones concretas van en `Suscriptions/Infrastructure/Persistence`.
- Diseña métodos pensando en invariantes del dominio; evita exponer detalles de EF Core en la interfaz.
