# Suscriptions/Interfaces/REST

Propósito

Carpeta que agrupa todos los elementos relacionados con la API REST del bounded context Suscriptions.

Convenciones

- Versiona los endpoints en la ruta: `/api/v1/`.
- Usa siempre lowercase para URLs (por ejemplo: `/api/v1/plans`).
- Retorna códigos HTTP apropiados (201 para creación, 400 validación, 409 conflicto, 500 error servidor).

Qué incluir

- Controllers, Resources y Transform (mappers).
- Documentación OpenAPI (Swashbuckle) asociada a los controllers.

Regla

- No pongas lógica de negocio en controllers; solo orquestación y llamadas a Application handlers.
