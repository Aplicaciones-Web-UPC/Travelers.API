# Shared/Application/Internal

Propósito

Contiene implementaciones internas reutilizables para la capa de aplicación que no deben ser expuestas públicamente.

Qué debe ir aquí

- Implementaciones concretas de helpers de application.
- Pipelines, middlewares y mecanismos de mediación (ej. integraciones con MediatR) si son compartidos.
- Clases internas auxiliares para los casos de uso genéricos.

Nota

Este directorio es para elementos de soporte; la lógica de aplicación específica de un bounded context no debe ir aquí.
