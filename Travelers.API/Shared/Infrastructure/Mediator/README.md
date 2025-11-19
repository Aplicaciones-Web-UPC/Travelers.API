# Shared/Infrastructure/Mediator

Propósito

Contiene adaptaciones y helpers para integrar bibliotecas de mediación (por ejemplo MediatR) a nivel cross-cutting.

Qué incluir

- Registraciones de DI para handlers comunes.
- Middlewares/pipelines compartidos.

Regla

Handlers del dominio deben residir en el bounded context correspondiente; aquí solo va aquello que es reusado por más de un contexto.
