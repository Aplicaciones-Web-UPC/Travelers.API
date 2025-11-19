# Suscriptions/Interfaces

Propósito

Contiene las adaptaciones de entrada (API REST) para el bounded context Suscriptions: controllers, recursos, validadores y mapeadores.

Qué incluir

- Controllers REST que exponen los endpoints bajo `/api/v1/...`.
- Resources: DTOs para requests/responses de la API.
- Transform: mappers entre resources y comandos o DTOs de Application.

Regla

- Documenta los endpoints con OpenAPI/Swashbuckle.
- Mantén aquí solo código de entrada; la lógica de aplicación debe invocar servicios de `Application`.
