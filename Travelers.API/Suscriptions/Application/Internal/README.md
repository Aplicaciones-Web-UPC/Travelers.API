# Suscriptions/Application/Internal

Propósito

Clases auxiliares, validadores y helpers que apoyan la capa `Application` del bounded context Suscriptions.

Qué incluir

- Validadores específicos de casos de uso.
- Mappers internos o extensiones usadas por los handlers.
- Clases de soporte para orchestration de workflows dentro de Application.

Regla

No mezcles lógica de dominio aquí; esa permanece en `Domain`.
