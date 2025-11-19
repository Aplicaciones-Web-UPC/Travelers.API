# Suscriptions/Infrastructure/Persistence

Propósito

Implementación de persistencia para el bounded context Suscriptions: DbContext específico, configuraciones de entidades y repositorios EF Core.

Qué incluir

- `DbContext` específico del contexto o la configuración extendida desde `Shared`.
- EntityTypeConfiguration (IEntityTypeConfiguration<T>) para las entidades (por ejemplo, PlanConfiguration).
- Implementaciones de repositorios (por ejemplo `EfPlanRepository`).

Reglas

- Según tu convención, las extensiones específicas de `ModelBuilder` para este contexto deben ubicarse en `API/Plans/Infrastructure/Persistence/EFC/Configuration/ModelBuilderExtensions.cs` como me solicitaste. Desde `AppDbContext` utiliza `builder.ApplyPlansConfiguration();`.
- Mantén migraciones y connection strings en la capa de infraestructura o en el proyecto de inicio según convenga.
