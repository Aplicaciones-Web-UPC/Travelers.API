# Suscriptions/Domain/Model/ValueObjects

Propósito

Contiene value objects del dominio, es decir tipos inmutables que representan conceptos (por ejemplo, `PlanName` si lo consideras necesario) y encapsulan validaciones.

Qué incluir

- Clases inmutables que representan valores y sus validaciones.
- Constructores/Factory methods para crear instancias válidas.

Reglas

- Implementa `Equals`/`GetHashCode` apropiadamente.
- Manténlos inmutables y evita lógica de infraestructura en ellos.
