using System.ComponentModel.DataAnnotations;

namespace Travelers.API.Suscriptions.Interfaces.REST.Resources;

/// <summary>
/// Request payload to create a new Plan.
/// </summary>
/// <remarks>
/// Implementado por: [Tu Nombre y Apellidos]
/// </remarks>
public class CreatePlanRequest
{
    /// <summary>Unique plan name (max 120 chars).</summary>
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    /// <summary>Maximum users allowed (> 0).</summary>
    [Range(1, int.MaxValue)]
    public int MaxUsers { get; set; }
    /// <summary>1 if default plan, 0 otherwise.</summary>
    [Range(0, 1)]
    public int IsDefault { get; set; }
    /// <summary>Monetization strategy (restricted by EMonetizationStrategy).</summary>
    [Required]
    public int MonetizationStrategyId { get; set; }
}