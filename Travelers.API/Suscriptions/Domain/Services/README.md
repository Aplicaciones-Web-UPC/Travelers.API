# Suscriptions/Domain/Services

Propósito

Contiene servicios de dominio que encapsulan operaciones que no encajan naturalmente en una sola entidad o value object.

Qué incluir

- Servicios que expresan lógica de dominio coordinada (ej. reglas para establecer el plan por defecto entre varios planes).
- Interfases del service y su implementación mínima en Infrastructure si son necesarias.

Regla

- Manténlos centrados en la lógica del negocio y no en detalles de infraestructura.
