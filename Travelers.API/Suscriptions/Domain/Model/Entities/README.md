# Suscriptions/Domain/Model/Entities

Propósito

Contiene entidades que forman parte de aggregates o que existen por sí solas dentro del bounded context Suscriptions.

Qué incluir

- Clases `Entity` con identidad propia y propiedades.
- Entidades que no sean aggregate roots deben vivir dentro del aggregate o marcadas adecuadamente.

Notas

- Usa Properties (no fields) para atributos públicos.
- Documenta con XML comments y agrega <remarks> Juan Carlos Angulo en clases principales.
