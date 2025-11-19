# Bounded Context: Suscriptions

Propósito

Esta carpeta contiene todo lo relacionado con el bounded context "Suscriptions" (subscriptions). Aquí van los artefactos del dominio de planes y estrategias de monetización: entidades, agregados, servicios de dominio, casos de uso (application), adaptadores de persistencia e interfaces REST.

Estructura recomendada

- Domain/: Modelo del dominio (entities, value objects, aggregates, domain services, events, queries, commands). Aquí vive la lógica del dominio.
- Application/: Casos de uso, comandos/queries, DTOs de aplicación, handlers (CQRS) y validaciones propias de application.
- Infrastructure/: Implementaciones concretas (EF Core, Repositories, Migrations, adaptadores externos).
- Interfaces/: Puertos/Adaptadores de entrada (REST Controllers, API resources, mappers/transform).

Reglas para decidir dónde ubicar algo

- Si contiene reglas de negocio, invariantes o lógica que modela conceptos del dominio, va en Domain.
- Si orquesta operaciones, valida solicitudes desde la perspectiva de la aplicación o hace coordinación entre repositorios/servicios, va en Application.
- Si es un controlador HTTP, DTOs de transporte, mapeadores entre recursos y modelos de aplicación, va en Interfaces/REST.
- Si es acceso a DB, implementaciones de repositorios, migraciones o configuraciones de EF, va en Infrastructure.

Notas

- Usa nombres en inglés para clases, propiedades y métodos.
- Mantén DDD táctico: agrega aggregate roots en Domain/Model/Aggregate.
- Documenta con XML comments incluyendo tu nombre en <remarks> (Juan Carlos Angulo).

Ejemplo rápido: "Plan" como Aggregate Root debe tener su entidad en Domain/Model/Aggregate, su interfaz de repositorio en Domain/Repositories y la implementación en Infrastructure/Persistence.

