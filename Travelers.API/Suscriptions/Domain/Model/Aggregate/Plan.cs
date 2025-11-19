using System.ComponentModel.DataAnnotations;
using Travelers.API.Suscriptions.Domain.Model.Entities;

namespace Travelers.API.Suscriptions.Domain.Model.Aggregate;

/// <summary>
/// Aggregate root representing a subscription Plan.
/// </summary>
/// <remarks>
/// Implementado por: [Tu Nombre y Apellidos]
/// </remarks>
public class Plan : AuditableEntity
{
    /// <summary>Identity key (auto-generated).</summary>
    public int Id { get; set; }

    /// <summary>Unique plan name (max 120 chars).</summary>
    [Required, MaxLength(120)] 
    public string Name { get; set; } = string.Empty;
    
    /// <summary>Maximum number of users allowed (> 0).</summary>
    [Required]
    public int MaxUsers { get; set; }
    
    /// <summary>1 if default plan, 0 otherwise.</summary>
    [Required]
    public int IsDefault { get; set; }
    
    /// <summary>Monetization strategy (restricted by EMonetizationStrategy).</summary>
    [Required]
    public int MonetizationStrategyId { get; set; }
}