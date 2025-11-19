# Suscriptions/Domain/Model/Queries

Propósito

Contiene objetos y modelos usados para consultas (read models) dentro del patrón CQRS.

Qué incluir

- DTOs/Query objects que describen parámetros de consulta.
- Modelos de lectura optimizados si aplica.

Regla

- Los handlers de queries y la lógica de lectura típicamente residen en `Application` o en un proyecto separado de ReadModel; aquí sólo los objetos que describen la consulta.
