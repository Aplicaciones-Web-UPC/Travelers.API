namespace Travelers.API.Suscriptions.Interfaces.REST.Resources;

/// <summary>
/// Response resource for Plan, excluding IsDefault as required.
/// </summary>
/// <remarks>
/// Implementado por: [Tu Nombre y Apellidos]
/// </remarks>
public class PlanResource
{
    /// <summary>Generated identity.</summary>
    public int Id { get; set; }
    /// <summary>Unique plan name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Maximum users allowed.</summary>
    public int MaxUsers { get; set; }
    /// <summary>Monetization strategy id.</summary>
    public int MonetizationStrategyId { get; set; }
}