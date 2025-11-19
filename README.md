# Travelers.API — Proyecto backend para travelers.io

Descripción general

Este repositorio contiene la implementación de la API backend para el ecosistema travelers.io. El objetivo principal es ofrecer endpoints REST para la gestión de planes (plans) y sus componentes relacionados dentro del bounded context `Suscriptions` (subscriptions). El proyecto está organizado con buenas prácticas de Domain-Driven Design (DDD) y una separación por capas (Domain, Application, Interfaces, Infrastructure), además de un espacio compartido `Shared` para utilidades reutilizables.

Autor

Juan Carlos Angulo

Estructura principal del repositorio

- `Travelers.API.sln` — solución de Visual Studio / dotnet.
- `Travelers.API/` — proyecto principal de la API.
  - `Program.cs` — punto de arranque y configuración.
  - `Properties/` — perfiles de lanzamiento (launchSettings.json).
  - `Shared/` — código compartido (dominio compartido, infraestructura, utilidades).
  - `Suscriptions/` — bounded context para planes y estrategias de monetización.

Resumen de capas (convenciones)

- Domain: modelos del dominio (entities, value objects, aggregates), interfaces de repositorio y servicios de dominio.
- Application: casos de uso (handlers), DTOs de aplicación, validaciones y orquestación (CQRS: commands/queries + handlers).
- Interfaces: adaptadores de entrada (REST controllers), resources (request/response DTOs) y mappers (transform).
- Infrastructure: implementaciones concretas — EF Core, configuraciones de DbContext, repositorios, mapeos a la BD.
- Shared: elementos cross-cutting reutilizables (conventions de EF, interfaces comunes, helpers, mediators).

Requisitos y convenciones importantes

- Lenguaje y estilo: C# con convenciones de nombres (UpperCamelCase para clases, properties, métodos; lowerCamelCase para campos privados).
- URLs: siempre en minúsculas y versionadas — por ejemplo: `/api/v1/plans`.
- Nombres de tablas: snake_case y en plural (ej. `plans`).
- Primary key: `id` (entero, autogenerado) para las tablas.
- Las Properties deben representar los atributos de entidades.
- Documentación: XML documentation comments en clases/métodos públicos; añade en <remarks> tu nombre (Juan Carlos Angulo) en objetos principales.

Persistencia

- Base de datos: MySQL en esquema `travelers`.
- Convención de persistencia: usa EF Core. Las extensiones para construcción de modelos específicas de `Plans` deben colocarse en `API/Plans/Infrastructure/Persistence/EFC/Configuration/ModelBuilderExtensions.cs` (según tu preferencia) y luego aplicarse desde `AppDbContext` con `builder.ApplyPlansConfiguration();`.

Endpoint de práctica (requerimiento de examen)

- Endpoint: `POST /api/v1/plans` — crear un plan.
  - Request: debe aceptar `name` (string), `maxUsers` (int), `isDefault` (int: 0 o 1), `monetizationStrategyId` (int, restringido por EMonetizationStrategy).
  - Response (201): resource que incluye `id`, `name`, `maxUsers`, `monetizationStrategyId` (NOTA: no debe incluir `isDefault`).
  - Reglas de negocio a aplicar en creación:
    - No permitir dos plans con el mismo `name` (retornar 409 Conflict con mensaje claro).
    - `maxUsers` debe ser > 0 (retornar 400 Bad Request si no).
    - `isDefault` sólo puede ser 0 o 1; además sólo puede existir un plan con `isDefault = 1` (si se intenta crear otro con `isDefault = 1`, debe gestionarse la regla: o devolver 409 Conflict o cambiar la lógica según diseño del dominio — usualmente se debe forzar a que haya sólo uno).
    - `monetizationStrategyId` debe corresponder a `EMonetizationStrategy` (valores válidos enumerados más abajo).

EMonetizationStrategy (valores válidos)

Por especificación, los valores posibles (ejemplos) son:

1. MonthlySubscription
2. YearlySubscription
3. PerTransactionFee
4. OneTimePurchase

(El documento decía que hay 9 posibilidades — asegúrate en el dominio de que la enumeración `EMonetizationStrategy` refleje las 9 opciones reales. Ajusta la lista aquí según la implementación final.)

Auditoría

- `Plan` es un aggregate root y por tanto es auditable: registra `createdAt` y `updatedAt` (o usa convenciones de `CreatedAt`/`UpdatedAt` en los entities).

Manejo de excepciones y códigos HTTP

- Validaciones de entrada: 400 Bad Request con detalle de errores.
- Conflictos de negocio (duplicados, único plan por defecto): 409 Conflict con mensaje human-friendly.
- Errores de servidor: 500 Internal Server Error con trazas en logging.

Documentación de la API

- Usamos OpenAPI/Swashbuckle para generar documentación. Si observas excepciones similares a `TypeLoadException` relacionadas con `Microsoft.OpenApi`, revisa las versiones de paquetes NuGet (Swashbuckle.AspNetCore y Microsoft.OpenApi) y alinea versiones compatibles con el target framework (.NET 8/9). Más abajo hay pasos rápidos.

Cómo ejecutar localmente (ejemplo Windows / cmd.exe)

1. Restorar paquetes:

```cmd
dotnet restore Travelers.API.sln
```

2. Compilar:

```cmd
dotnet build Travelers.API.sln
```

3. Ejecutar la API (desde el folder `Travelers.API`):

```cmd
cd Travelers.API
dotnet run
```

4. Alternativamente, ejecutar desde tu IDE (Visual Studio / Rider) usando el profile definido en `Properties/launchSettings.json`.

Migraciones y base de datos

- Si usas EF Core migrations: crea y aplica migraciones apuntando a la cadena de conexión MySQL definida en `appsettings.json`.

Solución rápida del error OpenAPI (TypeLoadException)

Si al levantar la aplicación aparece una excepción como la que mencionaste (System.TypeLoadException sobre `Microsoft.OpenApi`), sigue estos pasos:

1. Limpiar bin/obj:

```cmd
cd Travelers.API
rd /s /q bin
rd /s /q obj
```

2. Verificar `Travelers.API.csproj` y las versiones NuGet de Swashbuckle/Microsoft.OpenApi. Si hay una versión muy antigua o incompatible, actualiza el paquete Swashbuckle.AspNetCore a una versión estable que soporte tu target (por ejemplo `6.x` o la recomendada para .NET 8/9) y ejecuta `dotnet restore`.

3. Ejecuta `dotnet restore` y `dotnet build` nuevamente. Si el problema persiste, copia aquí el contenido de `Travelers.API.csproj` y lo revisaré.

Comprobaciones y buenas prácticas

- Mantén las reglas del dominio en `Domain` (invariantes dentro del aggregate Plan).
- Las validaciones de formato/DTO pueden hacerse en `Interfaces/REST` y validaciones de negocio en `Application` o en el aggregate.
- Implementa `IPlanRepository` en `Suscriptions/Infrastructure/Persistence` y registra su implementación en DI.

Contacto y notas finales

Este README es la guía general del proyecto. Si quieres, puedo:

- Implementar el endpoint `POST /api/v1/plans` completo siguiendo las reglas de negocio y las convenciones solicitadas.
- Arreglar el problema de OpenAPI editando `Travelers.API.csproj` y alineando paquetes (y ejecutar una compilación de prueba).

Dime cuál de las dos tareas quieres que realice ahora y continúo (resolver el error OpenAPI o implementar el endpoint POST para `plans`).

