# Carpeta Shared

Esta carpeta contiene elementos que son compartidos entre todos los bounded contexts del proyecto. Aquí debes colocar:
- Utilidades generales (helpers, extensiones).
- Configuración global (por ejemplo, convenciones de EF, snake_case, etc).
- Interfaces y abstracciones que pueden ser usadas por varios módulos.
- Repositorios base y UnitOfWork.

**¿Cuándo crear algo aquí?**
Cuando el código no pertenece a un dominio específico y puede ser reutilizado por varios contextos.
