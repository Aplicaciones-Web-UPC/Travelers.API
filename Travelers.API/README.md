# Travelers.API (Project)

Propósito

Este proyecto es la API backend para el ecosistema travelers.io. Contiene los bounded contexts y la aplicación de inicio.

Estructura relevante

- `Shared/`: código compartido entre bounded contexts (infraestructura, dominios comunes, utilidades).
- `Suscriptions/`: bounded context que contiene todo lo relacionado a planes y estrategias de monetización.
- `Program.cs`: punto de entrada y configuración de la aplicación.

Cómo empezar (desarrollo local)

1. Configura la cadena de conexión a MySQL en `appsettings.json` o `appsettings.Development.json` bajo la sección `ConnectionStrings`.
2. Ejecuta las migraciones o crea la base de datos manualmente en el esquema `travelers`.
3. Ejecuta la API desde tu IDE o con dotnet run.

Endpoint clave en práctica

- `POST /api/v1/plans` - crear un plan (implementado como ejercicio de examen).

Notas

- Sigue las convenciones DDD y la separación en capas descritas en los READMEs de los bounded contexts.
- Documenta con XML comments (incluye <remarks> con el autor: Juan Carlos Angulo).

