using System.ComponentModel.DataAnnotations;

namespace Travelers.API.Suscriptions.Interfaces.REST.Resources;

public class UpdatePlanRequest
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;
    [Range(1, int.MaxValue)]
    public int MaxUsers { get; set; }
    [Range(0, 1)]
    public int IsDefault { get; set; }
    [Required]
    public int MonetizationStrategyId { get; set; }
}