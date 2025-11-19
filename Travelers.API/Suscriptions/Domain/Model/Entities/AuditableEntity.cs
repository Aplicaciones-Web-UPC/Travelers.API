namespace Travelers.API.Suscriptions.Domain.Model.Entities;

/// <summary>
/// Base class for auditable entities with creation and last update timestamps.
/// </summary>
/// <remarks>
/// Implementado por: [Tu Nombre y Apellidos]
/// </remarks>
public abstract class AuditableEntity
{
    /// <summary>UTC creation timestamp.</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>UTC last update timestamp.</summary>
    public DateTime UpdatedAt { get; set; }
}