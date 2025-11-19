# Suscriptions/Domain/Model/Aggregate

Propósito

Contiene aggregate roots del bounded context Suscriptions. Un aggregate root es la raíz de consistencia y encapsula invariantes del negocio.

Qué incluir

- Clases de aggregate root (por ejemplo, `Plan`).
- Entidades y value objects que formen parte del aggregate y solo sean accesibles a través de la raíz.

Reglas y ejemplos

- `Plan` debe ser un aggregate root y mantener invariantes (único `name`, `maxUsers > 0`, único `isDefault = 1`).
- Evita exponer colecciones mutables públicamente; provee métodos del dominio (ej. `SetDefault()`, `UpdateMaxUsers(int)`).

Nota

Documenta con XML comments y añade <remarks> con tu nombre (Juan Carlos Angulo).
